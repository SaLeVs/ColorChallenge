using UnityEngine;

[CreateAssetMenu(fileName = "NewWeaponData", menuName = "ScriptableObjects/Weapon Data")]
public class WeaponDataSO : ScriptableObject
{
    public int itemId;
    public string weaponName;
    public Sprite image;
    public WeaponRarity rarity;
    public float fireRate;
    public int bullets;
    public ProjectileDataSO projectileData;
    public GameObject prefab;
}
