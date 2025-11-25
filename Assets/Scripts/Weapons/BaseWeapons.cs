using System;
using Sortify;
using Unity.Netcode;
using UnityEngine;

public abstract class BaseWeapons : NetworkBehaviour
{
    public Action<float> OnAmmoChanged;
    
    [BetterHeader("References")]
    [SerializeField] protected WeaponDataSO weaponData;
    [SerializeField] protected InputReader inputReader;
    [SerializeField] protected Transform firePoint;

    public WeaponDataSO WeaponData => weaponData;
    
    public abstract void Initialize();
    public abstract void Shoot();
    public abstract void SetColorIndex(int colorIndex);
    public abstract void Uninitialize();
}
