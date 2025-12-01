using UnityEngine;

public class DestroyProjectile : MonoBehaviour
{
    [SerializeField] private BaseCollisionController collision;

    private void OnEnable()
    {
        collision.OnCollisionEvent += BaseCollisionController_DestroyOnContact;
        collision.OnTriggerEvent += BaseCollisionController_DestroyOnContact;
    }
    
    private void BaseCollisionController_DestroyOnContact(Collision other)
    {
        ObjectPoolManager.ReturnObjectToPool(gameObject);
    }
    
    private void BaseCollisionController_DestroyOnContact(Collider other)
    {
        ObjectPoolManager.ReturnObjectToPool(gameObject);
    }
    
    private void OnDisable()
    {
        collision.OnCollisionEvent -= BaseCollisionController_DestroyOnContact;
        collision.OnTriggerEvent -= BaseCollisionController_DestroyOnContact;
    }
}
