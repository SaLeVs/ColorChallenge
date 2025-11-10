using UnityEngine;

[CreateAssetMenu(fileName = "NewProjectileData", menuName = "ScriptableObjects/Projectile Data")]
public class ProjectileDataSO : ScriptableObject
{
    public float speed;
    public float damage;
    public float knockback;
    public GameObject hitEffectPrefab;
    public GameObject serverProjectilePrefab;
    public GameObject clientProjectilePrefab;
}
