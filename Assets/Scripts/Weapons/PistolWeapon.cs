using System.Collections;
using Sortify;
using Unity.Netcode;
using UnityEngine;

public class PistolWeapon : BaseWeapons
{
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


    private void OnEnable()
    {
        PlayerAimCamera.OnWorldAimOriginChanged += PlayerAimCamera_OnWorldAimOriginChanged;
    }
    
    private void InputReader_OnShootEvent(bool isShooting)
    {
        RequestShootToServerRpc(isShooting, _aimDirection);
    }
    
    private void PlayerAimCamera_OnWorldAimOriginChanged(ulong clientId, Vector3 worldOrigin)
    {
        if (this == null) return;
        if (!isActiveAndEnabled) return;
        
        if (clientId != OwnerClientId) return;
        
        _aimDirection = (worldOrigin - firePoint.position).normalized;
    }
    
    public override void SetColorIndex(int colorIndex)
    {
        _currentColorIndex = colorIndex;
        ApplyMuzzleColor();
    }
    
    public override void Initialize()
    {
        _timeBetweenShoots = new WaitForSeconds(weaponData.fireRate);
        _muzzleFlashTime =  new WaitForSeconds(muzzleFlashDuration);
        
        _currentBullets = weaponData.bullets;
        
        if (!IsOwner) return;
        
        inputReader.OnShootEvent += InputReader_OnShootEvent;
        PlayerAimCamera.OnWorldAimOriginChanged += PlayerAimCamera_OnWorldAimOriginChanged;
        ApplyMuzzleColor();
    }
    

    [Rpc(SendTo.Server, RequireOwnership = false)]
    private void RequestShootToServerRpc(bool isShooting, Vector3 aimDirection)
    {
        _serverIsShooting = isShooting;
        _aimDirection = aimDirection;

        
        if(isShooting && _shootRoutine == null && _currentBullets > 0)
        {
            _shootRoutine = StartCoroutine(ShootCoroutine());
        }
        else if (!_serverIsShooting && _shootRoutine != null)
        {
            StopCoroutine(_shootRoutine);
            _shootRoutine = null;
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
        SpawnDummyProjectile();
    }
    
    private void SpawnDummyProjectile()
    {
        ApplyMuzzleColor();
        
        muzzleFlash.SetActive(true);
        _muzzleFlashRoutine ??= StartCoroutine(MuzzleFlashRoutine());
        
        GameObject projectileInstance = ObjectPoolManager.SpawnObject(weaponData.projectileData.clientProjectilePrefab, 
           firePoint.position, Quaternion.LookRotation(_aimDirection, Vector3.up));

        if (projectileInstance.TryGetComponent(out PlayerParticlesColor projectileColor))
        {
            projectileColor.SetColorIndex(_currentColorIndex);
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
    
    private void OnDisable()
    {
        PlayerAimCamera.OnWorldAimOriginChanged -= PlayerAimCamera_OnWorldAimOriginChanged;
    }
    
    public override void Uninitialize()
    {
        if (!IsOwner) return;
        
        inputReader.OnShootEvent -= InputReader_OnShootEvent;
        PlayerAimCamera.OnWorldAimOriginChanged -= PlayerAimCamera_OnWorldAimOriginChanged;
        _currentColorIndex = 0;

        if (_shootRoutine == null) return;
        
        StopCoroutine(_shootRoutine);
        _shootRoutine = null;
    }

}
