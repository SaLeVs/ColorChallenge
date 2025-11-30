using System;
using Sortify;
using Unity.Netcode;
using UnityEngine;

public class PlayerInventory : NetworkBehaviour
{
    public event Action<BaseWeapons> OnWeaponChanged;
    
    [BetterHeader("References")]
    [SerializeField] private Transform weaponHolder;
    [SerializeField] private WeaponListSO weaponListMaster;
    [SerializeField] private PlayerStateDriver playerStateDriver;
    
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
            
            if (_currentWeapon.TryGetComponent(out BaseWeapons baseWeapons))
            {
                baseWeapons.SetColorIndex(playerStateDriver.colorIndex.Value);
                OnWeaponChanged?.Invoke(baseWeapons);
            }
            else
            {
                OnWeaponChanged?.Invoke(null);
            }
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
    
    
    [Rpc(SendTo.Server)]
    public void RequestRemoveWeaponServerRpc()
    {
        if (!IsServer) return;

        if (_currentWeapon == null) return;
        
        if (_currentWeapon.TryGetComponent(out NetworkObject networkObject))
        {
            RemoveWeaponClientRpc(networkObject);
            networkObject.Despawn();
            
            _currentWeaponData = null;
        }
        
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void RemoveWeaponClientRpc(NetworkObjectReference weaponReference)
    {
        if (weaponReference.TryGet(out NetworkObject networkObject))
        {
            _currentWeapon = networkObject.gameObject;
            UninitializeWeapon(_currentWeapon);
        }

    }
    private void UninitializeWeapon(GameObject currentWeapon)
    {
        if (currentWeapon == null) return;
        
        if (currentWeapon.TryGetComponent(out FollowTransform followTransform))
        {
            followTransform.SetTarget(null);
        }
        
        if (currentWeapon.TryGetComponent(out BaseWeapons baseWeapons))
        {
            baseWeapons.Uninitialize();
        }
        
        currentWeapon.SetActive(false);
        _currentWeapon = null;
        OnWeaponChanged?.Invoke(null);
    }


    public override void OnNetworkDespawn()
    {
        if (_currentWeapon != null)
        {
            UninitializeWeapon(_currentWeapon); 
            
            if (IsServer)
            {
                if (_currentWeapon.TryGetComponent(out NetworkObject weaponNetworkObject) && weaponNetworkObject.IsSpawned)
                {
                    weaponNetworkObject.Despawn(); 
                }
            }
        }
    
        _currentWeapon = null;
        _currentWeaponData = null;
        
    }
}
