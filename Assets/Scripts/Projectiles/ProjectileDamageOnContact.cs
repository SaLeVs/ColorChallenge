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
        if (!colliderObject.rigidbody) return;
        
        if (colliderObject.transform.root.TryGetComponent(out NetworkObject networkObject))
        {
            if (networkObject.OwnerClientId == _ownerId)
            {
                return;
            }
        }
        
        if (colliderObject.transform.root.TryGetComponent(out IDamageable damageable))
        {
            damageable.TakeDamage(projectileData.damage);
        }
    }

    private void OnDisable()
    {
        collisionController.OnCollisionEvent -= BaseCollisionController_OnCollisionEvent;
    }
}
