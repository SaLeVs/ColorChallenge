using System;
using System.Collections.Generic;
using Sortify;
using Unity.Netcode;
using UnityEngine;
using Random = UnityEngine.Random;

public class ItemBox : NetworkBehaviour
{
    public event Action<ItemBox> OnBoxCollected;
    
    [BetterHeader("References")]
    [SerializeField] private BaseCollisionController collisionController;
    [SerializeField] private List<WeaponDataSO> weaponsSelectedsForBox; 
    
    private NetworkVariable<int> _selectedItemId = new NetworkVariable<int>(0);
    private List<int> _itemIds = new List<int>();
    private bool _hasBoxCollected;
    
        
    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;
        
        _itemIds.Clear();
        
        foreach (WeaponDataSO weapon in weaponsSelectedsForBox)
        {
            _itemIds.Add(weapon.itemId);
        }
        
        collisionController.OnTriggerEvent += BaseCollisionController_OnTriggerEvent;
    }

    private void BaseCollisionController_OnTriggerEvent(Collider colliderObject)
    {
        if (_hasBoxCollected) return;
        
        _hasBoxCollected = true;
        
        if (colliderObject.attachedRigidbody == null) return;

        if (colliderObject.transform.root.TryGetComponent(out PlayerInventory playerInventory))
        {
            playerInventory.RequestRemoveWeaponServerRpc();
            playerInventory.RequestAddWeaponServerRpc(_selectedItemId.Value);
        }
        
        OnBoxCollected?.Invoke(this);
    }

    public void ResetBox()
    {
        if (!IsServer) return;

        _hasBoxCollected = false;
        
        if (_itemIds.Count > 0)
        {
            int randomIndex = Random.Range(0, _itemIds.Count);
            _selectedItemId.Value = _itemIds[randomIndex];
        }
    }
    
    
    public override void OnNetworkDespawn()
    {
        if (!IsServer) return;
        
        collisionController.OnTriggerEvent -= BaseCollisionController_OnTriggerEvent;
    }
}
