using UnityEngine;

public class SpawnHitEffect : MonoBehaviour
{
    [SerializeField] private BaseCollisionController collisionController;
    [SerializeField] private ProjectileDataSO projectileData;
    [SerializeField] private Transform hitEffectPoint;

    
    private void OnEnable()
    {
        collisionController.OnTriggerEvent += BaseCollisionController_OnTriggerEvent;
        
    }

    private void BaseCollisionController_OnTriggerEvent(Collider other)
    {
        ObjectPoolManager.SpawnObject(projectileData.hitEffectPrefab, hitEffectPoint.position, hitEffectPoint.rotation);
        Debug.Log($"Spawned hit effect {hitEffectPoint.position}, {hitEffectPoint.rotation}");
    }

    private void OnDisable()
    {
        collisionController.OnTriggerEvent -= BaseCollisionController_OnTriggerEvent;
        
    }
    
}
