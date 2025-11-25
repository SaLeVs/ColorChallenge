using UnityEngine;

public class SpawnHitEffect : MonoBehaviour
{
    [SerializeField] private BaseCollisionController collisionController;
    [SerializeField] private ProjectileDataSO projectileData;
    [SerializeField] private Transform hitEffectSpawnPoint;
    [SerializeField] private PlayerParticlesColor playerParticlesColor;

    private int _currentColorIndex;
    
    
    private void OnEnable()
    {
        collisionController.OnCollisionEvent += BaseCollisionController_OnCollisionEvent;
        _currentColorIndex = playerParticlesColor.CurrentColorIndex;
    }

    private void BaseCollisionController_OnCollisionEvent(Collision other)
    {
        GameObject effectInstance = ObjectPoolManager.SpawnObject(projectileData.hitEffectPrefab, transform.position, hitEffectSpawnPoint.rotation);
        
        if (effectInstance.TryGetComponent(out PlayerParticlesColor particlesColor))
        {
            particlesColor.SetParticlesColorByIndex(_currentColorIndex);
        }
    }

    private void OnDisable()
    {
        collisionController.OnCollisionEvent -= BaseCollisionController_OnCollisionEvent;
        
    }
    
}
