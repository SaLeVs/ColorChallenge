using UnityEngine;

public class SpawnHitEffect : MonoBehaviour
{
    [SerializeField] private BaseCollisionController collisionController;
    [SerializeField] private ProjectileDataSO projectileData;
    [SerializeField] private Transform hitEffectSpawnPoint;

    
    private void OnEnable()
    {
        collisionController.OnTriggerEvent += BaseCollisionController_OnTriggerEvent;
        
    }

    private void BaseCollisionController_OnTriggerEvent(Collider other)
    {
        ObjectPoolManager.SpawnObject(projectileData.hitEffectPrefab, transform.position, hitEffectSpawnPoint.rotation);
    }

    private void OnDisable()
    {
        collisionController.OnTriggerEvent -= BaseCollisionController_OnTriggerEvent;
        
    }
    
}
