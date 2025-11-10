using UnityEngine;

public class SpawnHitEffect : MonoBehaviour
{
    [SerializeField] private BaseCollisionController collisionController;
    [SerializeField] private ProjectileDataSO projectileData;
    [SerializeField] private Transform hitEffectSpawnPoint;

    
    private void OnEnable()
    {
        collisionController.OnCollisionEvent += BaseCollisionController_OnCollisionEvent;
        
    }

    private void BaseCollisionController_OnCollisionEvent(Collision other)
    {
        ObjectPoolManager.SpawnObject(projectileData.hitEffectPrefab, transform.position, hitEffectSpawnPoint.rotation);
    }

    private void OnDisable()
    {
        collisionController.OnCollisionEvent -= BaseCollisionController_OnCollisionEvent;
        
    }
    
}
