using Sortify;
using Unity.Netcode;
using UnityEngine;

public abstract class BaseWeapons : NetworkBehaviour
{
    [BetterHeader("References")]
    [SerializeField] protected WeaponDataSO weaponData;
    [SerializeField] protected InputReader inputReader;
    [SerializeField] protected Transform firePoint;

    public abstract void Initialize();
    public abstract void Shoot();

    public abstract void Uninitialize();
}
