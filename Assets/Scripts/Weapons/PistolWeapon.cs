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

    
    private void InputReader_OnShootEvent(bool isShooting)
    {
        RequestShootToServerRpc(isShooting);
    }

    public override void Initialize()
    {
        _timeBetweenShoots = new WaitForSeconds(weaponData.fireRate);
        _muzzleFlashTime =  new WaitForSeconds(muzzleFlashDuration);
        
        _currentBullets = weaponData.bullets;
        
        if (!IsOwner) return;
        
        inputReader.OnShootEvent += InputReader_OnShootEvent;

    }
    
    [Rpc(SendTo.Server, RequireOwnership = false)]
    private void RequestShootToServerRpc(bool isShooting)
    {
        _serverIsShooting = isShooting;
        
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
        SpawnDummyProjectileClientRpc();
        
        GameObject projectileInstance = ObjectPoolManager.SpawnObject(weaponData.projectileData.serverProjectilePrefab, firePoint.position, firePoint.rotation);
        
        if (projectileInstance.TryGetComponent(out ProjectileDamageOnContact projectileDamage))
        {
            projectileDamage.SetOwner(OwnerClientId); // maybe make an interface can be good here
        }
        
        _currentBullets--;
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void SpawnDummyProjectileClientRpc()
    {
        SpawnDummyProjectile();
    }
    
    private void SpawnDummyProjectile()
    {
        muzzleFlash.SetActive(true);
        _muzzleFlashRoutine ??= StartCoroutine(MuzzleFlashRoutine());
        ObjectPoolManager.SpawnObject(weaponData.projectileData.clientProjectilePrefab, firePoint.position, firePoint.rotation);
    }

    private IEnumerator MuzzleFlashRoutine()
    {
        yield return _muzzleFlashTime;
        muzzleFlash.SetActive(false);
        _muzzleFlashRoutine = null;
    }

    public override void Uninitialize()
    {
        if (!IsOwner) return;
        
        inputReader.OnShootEvent -= InputReader_OnShootEvent;

        if (_shootRoutine == null) return;
        
        StopCoroutine(_shootRoutine);
        _shootRoutine = null;
    }

}
