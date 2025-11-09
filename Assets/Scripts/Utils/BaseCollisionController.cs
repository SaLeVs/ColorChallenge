using System;
using Sortify;
using UnityEngine;

public class BaseCollisionController : MonoBehaviour
{
    public event Action<Collider> OnTriggerEvent;
    public event Action<Collision> OnCollisionEvent;
    
    
    private void OnTriggerEnter(Collider other)
    {
        OnTriggerEvent?.Invoke(other);
    }
    
    private void OnCollisionEnter(Collision collision)
    {
        OnCollisionEvent?.Invoke(collision);
        
    }
    
}
