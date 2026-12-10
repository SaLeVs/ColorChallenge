using System;
using System.Collections;
using Sortify;
using Unity.Netcode;
using UnityEngine;

public class SubmachineWeapon : BaseWeapons
{
    public static event Action<Vector3> OnSubmachineSound;
    public static event Action<Vector3> OnNoAmmoSound;
    
    [SerializeField] private GameObject muzzleFlash;
    
    [BetterHeader("Settings")]
    [SerializeField] private float muzzleFlashDuration;
    
    private Coroutine _shootRoutine;
    private Coroutine _muzzleFlashRoutine;
    private WaitForSeconds _timeBetweenShoots;
    private WaitForSeconds _muzzleFlashTime;

    private int _currentBullets;
    private bool _serverIsShooting;
    private Vector3 _aimDirection;
    private int _currentColorIndex;
    private bool _isAiming;
    
    public override void Initialize()
    {
        _timeBetweenShoots = new WaitForSeconds(weaponData.fireRate);
        _muzzleFlashTime =  new WaitForSeconds(muzzleFlashDuration);
        _currentBullets = weaponData.bullets;
        
        if (!IsOwner) return;
        
        inputReader = RebindManager.Instance.GetInputReader();
        PlayerAimCamera.OnWorldAimOriginChanged += PlayerAimCamera_OnWorldAimOriginChanged;
        inputReader.OnShootEvent += InputReader_OnShootEvent;
        inputReader.OnAimEvent += InputReader_OnAimEvent;
        
        // If the weapon is picked up while already aiming, start in the aiming state.
        _isAiming = false;
        if (NetworkManager.LocalClient != null && NetworkManager.LocalClient.PlayerObject != null)
        {
            PlayerAimCamera aimCamera = NetworkManager.LocalClient.PlayerObject.GetComponentInChildren<PlayerAimCamera>();
            if (aimCamera != null) _isAiming = aimCamera.IsAiming;
        }
        ApplyMuzzleColor();
    }
    
    
    private void PlayerAimCamera_OnWorldAimOriginChanged(ulong clientId, Vector3 worldOrigin)
    {
        if (clientId != OwnerClientId) return;
        if (firePoint == null) return;
        
        _aimDirection = (worldOrigin - firePoint.position).normalized;
        UpdateAimServerRpc(_aimDirection); 
    }
    
    [Rpc(SendTo.Server, RequireOwnership = true)]
    private void UpdateAimServerRpc(Vector3 newAim)
    {
        _aimDirection = newAim;
    }
    
    private void InputReader_OnShootEvent(bool isShooting)
    {
        // Always send "stop", otherwise releasing aim before the trigger kept the weapon firing until empty.
        if (!isShooting)
        {
            RequestShootToServerRpc(false, _aimDirection);
            return;
        }

        if (!_isAiming) return;

        // No-ammo sound plays on the shooter's machine (it used to play only on the host).
        if (_currentBullets <= 0)
        {
            OnNoAmmoSound?.Invoke(transform.position);
            return;
        }

        RequestShootToServerRpc(true, _aimDirection);
    }

    private void InputReader_OnAimEvent(bool isAiming)
    {
        _isAiming = isAiming;

        if (!isAiming)
            RequestShootToServerRpc(false, _aimDirection);
    }
    public override void SetColorIndex(int colorIndex)
    {
        _currentColorIndex = colorIndex;
        ApplyMuzzleColor();
    }
    
    
    [Rpc(SendTo.Server, RequireOwnership = true)]
    private void RequestShootToServerRpc(bool isShooting, Vector3 aimDirection)
    {
        _serverIsShooting = isShooting;
        _aimDirection = aimDirection;
        
        if(isShooting && _shootRoutine == null && _currentBullets > 0)
        {
            _shootRoutine = StartCoroutine(ShootCoroutine());
        }
    } 

    private IEnumerator ShootCoroutine()
    {
        while (_serverIsShooting && _currentBullets > 0)
        {
            Shoot(); 
            yield return _timeBetweenShoots;
        }
        _shootRoutine = null;
    }

    public override void Shoot()
    {
        _currentBullets--;
        
        SpawnDummyProjectileClientRpc(_aimDirection, _currentBullets, _currentColorIndex);
        GameObject projectileInstance = ObjectPoolManager.SpawnObject(weaponData.projectileData.serverProjectilePrefab, firePoint.position, Quaternion.LookRotation(_aimDirection, Vector3.up));
        
        if (projectileInstance.TryGetComponent(out ProjectileDamageOnContact projectileDamage))
        {
            projectileDamage.SetOwner(OwnerClientId); // maybe make an interface can be good here
        }
    }

    

    [Rpc(SendTo.ClientsAndHost)]
    private void SpawnDummyProjectileClientRpc(Vector3 aimDirection, int currentBullets, int currentColorIndex)
    {
        _currentBullets = currentBullets;
        OnAmmoChanged?.Invoke(_currentBullets);
        _aimDirection = aimDirection;
        _currentColorIndex = currentColorIndex;
        SpawnDummyProjectile(aimDirection);
        OnSubmachineSound?.Invoke(transform.position);
    }
    
    private void SpawnDummyProjectile(Vector3 aimDirection)
    {
        ApplyMuzzleColor();
        
        muzzleFlash.SetActive(true);
        _muzzleFlashRoutine ??= StartCoroutine(MuzzleFlashRoutine());
        
        GameObject projectileInstance = ObjectPoolManager.SpawnObject(weaponData.projectileData.clientProjectilePrefab, 
           firePoint.position, Quaternion.LookRotation(aimDirection, Vector3.up));

        if (projectileInstance.TryGetComponent(out PlayerParticlesColor projectileColor))
        {
            projectileColor.SetParticlesColorByIndex(_currentColorIndex);
        }
    }

    private IEnumerator MuzzleFlashRoutine()
    {
        yield return _muzzleFlashTime;
        muzzleFlash.SetActive(false);
        _muzzleFlashRoutine = null;
    }

    private void ApplyMuzzleColor()
    {
        if (muzzleFlash.TryGetComponent(out PlayerParticlesColor particles))
        {
            particles.SetParticlesColorByIndex(_currentColorIndex);
        }
    }
    
    public override void Uninitialize()
    {
        // Stop firing on every machine (including the host for other players' weapons), so a weapon
        // removed mid-burst does not keep _shootRoutine/_muzzleFlashRoutine stuck as non-null.
        _serverIsShooting = false;
        _isAiming = false;
        
        if (_shootRoutine != null)
        {
            StopCoroutine(_shootRoutine);
            _shootRoutine = null;
        }
        
        if (_muzzleFlashRoutine != null)
        {
            StopCoroutine(_muzzleFlashRoutine);
            _muzzleFlashRoutine = null;
        }
        muzzleFlash.SetActive(false);
        
        if (!IsOwner) return;
        
        inputReader.OnShootEvent -= InputReader_OnShootEvent;
        inputReader.OnAimEvent -= InputReader_OnAimEvent;
        PlayerAimCamera.OnWorldAimOriginChanged -= PlayerAimCamera_OnWorldAimOriginChanged;
    }
}
