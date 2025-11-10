using UnityEngine;

public class SpawnHitEffect : MonoBehaviour
{
    [SerializeField] private BaseCollisionController collisionController;
    [SerializeField] private ProjectileDataSO projectileData;
    [SerializeField] private Transform hitEffectPoint;
    [SerializeField] private GameObject debugCube;

    
    private void OnEnable()
    {
        collisionController.OnTriggerEvent += BaseCollisionController_OnTriggerEvent;
        
    }

    private void BaseCollisionController_OnTriggerEvent(Collider other)
    {
        ObjectPoolManager.SpawnObject(projectileData.hitEffectPrefab, transform.position, Quaternion.identity);
        Instantiate(debugCube, transform.position, Quaternion.identity);
        Debug.Log($"Spawned hit effect {transform.position}, {Quaternion.identity}");
    }

    private void OnDisable()
    {
        collisionController.OnTriggerEvent -= BaseCollisionController_OnTriggerEvent;
        
    }
    
}
