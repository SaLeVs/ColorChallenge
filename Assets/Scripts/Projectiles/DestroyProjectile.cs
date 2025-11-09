using UnityEngine;

public class DestroyProjectile : MonoBehaviour
{
    [SerializeField] private BaseCollisionController collision;

    private void OnEnable()
    {
        collision.OnTriggerEvent += BaseCollisionController_DestroyOnContact;
    }
    
    private void BaseCollisionController_DestroyOnContact(Collider other)
    {
        Debug.Log($"Destroyed by collider {other.name}");
        ObjectPoolManager.ReturnObjectToPool(gameObject);
    }
    
    private void OnDisable()
    {
        collision.OnTriggerEvent -= BaseCollisionController_DestroyOnContact;
    }
}
