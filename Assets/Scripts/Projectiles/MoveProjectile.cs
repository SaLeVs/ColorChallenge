using Sortify;
using UnityEngine;

public class MoveProjectile : MonoBehaviour
{
    [BetterHeader("References")]
    [SerializeField] private Rigidbody rb;
    [SerializeField] private ProjectileDataSO projectileData;   
    
    private void OnEnable()
    {
        rb.linearVelocity = rb.transform.forward * projectileData.speed;
    }
}
