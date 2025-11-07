using UnityEngine;

public class SpawnHitEffect : MonoBehaviour
{
    [SerializeField] private BaseCollisionController collisionController;
    [SerializeField] private ProjectileDataSO projectileData;
    [SerializeField] private Transform hitEffectPoint;

    
    private void OnEnable()
    {
        collisionController.OnTriggerWithClosestPositionEvent += BaseCollisionController_OnTriggerEvent;
        
    }

    private void BaseCollisionController_OnTriggerEvent(Collider other, Vector3 closestPosition)
    {
        ObjectPoolManager.SpawnObject(projectileData.hitEffectPrefab, closestPosition, hitEffectPoint.rotation);
        
    }

    private void OnDisable()
    {
        collisionController.OnTriggerWithClosestPositionEvent -= BaseCollisionController_OnTriggerEvent;
        
    }
    
}
