using Sortify;
using Unity.Netcode;
using UnityEngine;

public class ProjectileDamageOnContact : MonoBehaviour
{
    [BetterHeader("References")]
    [SerializeField] private BaseCollisionController collisionController;
    [SerializeField] private ProjectileDataSO projectileData;
    
    private ulong _ownerId;  
    
    private void OnEnable()
    {
        collisionController.OnCollisionEvent += BaseCollisionController_OnCollisionEvent;
    }

    public void SetOwner(ulong ownerId)
    {
        _ownerId = ownerId;
    }
    
    private void BaseCollisionController_OnCollisionEvent(Collision colliderObject)
    {
        Debug.Log($"Collision detected in {colliderObject.transform.name}");
        
        if (!colliderObject.rigidbody) return;
        
        if (colliderObject.transform.root.TryGetComponent(out NetworkObject networkObject))
        {
            if (networkObject.OwnerClientId == _ownerId)
            {
                Debug.Log("Projectile owner is the same as the collider");
                return;
            }
        }
        
        Debug.Log($"try to apply damage to {colliderObject.transform.root.name}");
        
        if (colliderObject.transform.root.TryGetComponent(out IDamageable damageable))
        {
            damageable.TakeDamage(projectileData.damage);
            Debug.Log("Applied " + projectileData.damage + " damage to " + colliderObject.transform.root.name);
        }
        else
        {
            Debug.Log("No IDamageable found on " + colliderObject.transform.root.name);
        }
    }

    private void OnDisable()
    {
        collisionController.OnCollisionEvent -= BaseCollisionController_OnCollisionEvent;
    }
}
