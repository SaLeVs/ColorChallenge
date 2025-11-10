using UnityEngine;

[CreateAssetMenu(fileName = "NewWeaponList", menuName = "ScriptableObjects/Weapon List")]
public class WeaponListSO : ScriptableObject
{
    public WeaponDataSO[] weapons;
}
