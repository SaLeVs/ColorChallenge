using UnityEngine;

public class SpawnHitEffect : MonoBehaviour
{
    [SerializeField] private BaseCollisionController collisionController;
    [SerializeField] private ProjectileDataSO projectileData;
    [SerializeField] private GameObject debugCube;

    
    private void OnEnable()
    {
        collisionController.OnTriggerEvent += BaseCollisionController_OnTriggerEvent;
        
    }

    private void BaseCollisionController_OnTriggerEvent(Collider other)
    {
        ObjectPoolManager.SpawnObject(projectileData.hitEffectPrefab, transform.position, projectileData.hitEffectPrefab.transform.rotation);
        Instantiate(debugCube, transform.position, Quaternion.identity);
    }

    private void OnDisable()
    {
        collisionController.OnTriggerEvent -= BaseCollisionController_OnTriggerEvent;
        
    }
    
}
