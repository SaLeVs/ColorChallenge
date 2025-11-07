using System;
using Sortify;
using Unity.Netcode;
using UnityEngine;

public class PlayerInventory : NetworkBehaviour
{
    [BetterHeader("References")]
    [SerializeField] private Transform weaponHolder;
    [SerializeField] private WeaponListSO weaponListMaster;
    
    private GameObject _currentWeapon;
    private WeaponDataSO _currentWeaponData;
    
    
    [Rpc(SendTo.Server)]
    public void RequestAddWeaponServerRpc(int itemId)
    {
        if (!IsServer) return;
        
        _currentWeaponData = WeaponListUtils.GetWeaponByItemId(weaponListMaster, itemId);
        
        GameObject weaponInstance = ObjectPoolManager.SpawnObject(_currentWeaponData.prefab, weaponHolder.position, weaponHolder.rotation);
        _currentWeapon = weaponInstance;
        
        if (weaponInstance.TryGetComponent(out NetworkObject networkObject))
        {
            networkObject.SpawnWithOwnership(OwnerClientId);
            AddWeaponClientRpc(networkObject);
        }
        
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void AddWeaponClientRpc(NetworkObjectReference weaponReference)
    {
        if (weaponReference.TryGet(out NetworkObject networkObject))
        {
            _currentWeapon = networkObject.gameObject;
            SetupWeapon(_currentWeapon);
        }

    }
    
    private void SetupWeapon(GameObject currentWeapon)
    {
        if (currentWeapon.TryGetComponent(out FollowTransform followTransform))
        {
            followTransform.SetTarget(weaponHolder);
        }
        
        if (currentWeapon.TryGetComponent(out BaseWeapons baseWeapons))
        {
            baseWeapons.Initialize();
        }
        
        currentWeapon.SetActive(true);
        
    }

    
    // [Rpc(SendTo.Server)]
    // public void RequestRemoveWeaponServerRpc()
    // {
    //     _currentWeapon.SetActive(false);
    //     _currentWeapon = null;
    //     
    //     RemoveWeaponClientRpc();
    //     
    // }
    //
    // [Rpc(SendTo.ClientsAndHost)]
    // private void RemoveWeaponClientRpc()
    // {
    //     RemoveWeapon();
    //     
    // }
    //
    // private void RemoveWeapon()
    // {
    //     if (_currentWeapon.TryGetComponent(out BaseWeapons baseWeapons))
    //     {
    //         baseWeapons.Uninitialize();
    //     }
    //     _currentWeapon.SetActive(false);
    //     _currentWeapon = null;
    //     
    // }
    
}
