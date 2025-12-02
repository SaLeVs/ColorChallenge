using System;
using UnityEngine;

public class SpawnHitEffect : MonoBehaviour
{
    public static event Action<Vector3> OnHitEffectSound;
    
    [SerializeField] private BaseCollisionController collisionController;
    [SerializeField] private ProjectileDataSO projectileData;
    [SerializeField] private Transform hitEffectSpawnPoint;
    [SerializeField] private PlayerParticlesColor playerParticlesColor;
    
    
    private void OnEnable()
    {
        collisionController.OnCollisionEvent += BaseCollisionController_OnCollisionEvent;
        collisionController.OnTriggerEvent += BaseCollisionController_OnCollisionEvent;
    }

    private void BaseCollisionController_OnCollisionEvent(Collision other)
    {
        OnHitEffectSound?.Invoke(transform.position);
        GameObject effectInstance = ObjectPoolManager.SpawnObject(projectileData.hitEffectPrefab, transform.position, hitEffectSpawnPoint.rotation);
        
        if (effectInstance.TryGetComponent(out PlayerParticlesColor particlesColor))
        {
            particlesColor.SetParticlesColorByIndex(playerParticlesColor.CurrentColorIndex);
        }
    }
    
    private void BaseCollisionController_OnCollisionEvent(Collider other)
    {
        OnHitEffectSound?.Invoke(transform.position);
        GameObject effectInstance = ObjectPoolManager.SpawnObject(projectileData.hitEffectPrefab, transform.position, hitEffectSpawnPoint.rotation);
        
        if (effectInstance.TryGetComponent(out PlayerParticlesColor particlesColor))
        {
            particlesColor.SetParticlesColorByIndex(playerParticlesColor.CurrentColorIndex);
        }
    }

    private void OnDisable()
    {
        collisionController.OnCollisionEvent -= BaseCollisionController_OnCollisionEvent;
        collisionController.OnTriggerEvent -= BaseCollisionController_OnCollisionEvent;
    }
    
}
