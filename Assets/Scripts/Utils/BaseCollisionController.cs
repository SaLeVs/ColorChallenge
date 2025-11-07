using System;
using Sortify;
using UnityEngine;

public class BaseCollisionController : MonoBehaviour
{
    public event Action<Collider> OnTriggerEvent;
    public event Action<Collider, Vector3> OnTriggerWithClosestPositionEvent;
    public event Action<Collision> OnCollisionEvent;
    
    [BetterHeader("Settings")]
    [SerializeField] private bool sendTriggerWithClosestPosition;
    
    
    private void OnTriggerEnter(Collider other)
    {
        if (sendTriggerWithClosestPosition)
        {
            OnTriggerWithClosestPositionEvent?.Invoke(other, other.bounds.ClosestPoint(transform.position));
        }
        else
        {
            OnTriggerEvent?.Invoke(other);
        }
        
    }
    
    private void OnCollisionEnter(Collision collision)
    {
        OnCollisionEvent?.Invoke(collision);
        
    }
    
}
