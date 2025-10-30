using Unity.Netcode;
using UnityEngine;

public class VelocityController : NetworkBehaviour
{
    public NetworkVariable<float> MaxVelocity = new NetworkVariable<float>();
    [SerializeField] private Rigidbody rb;
    
    private Vector3 _flatVelocity;
    private Vector3 _limitedVelocity;
    private Vector3 _currentVelocity;
    

    private void FixedUpdate()
    {
        if (IsServer)
        {
            ApplySpeedClamp(MaxVelocity.Value);
        }
        
        if (IsOwner && !IsServer)
        {
            ApplySpeedClamp(MaxVelocity.Value);
        }
    }
    
    private void ApplySpeedClamp(float maxSpeed)
    {
        _currentVelocity = rb.linearVelocity;
        _flatVelocity = new Vector3(_currentVelocity.x, 0f, _currentVelocity.z);

        if (_flatVelocity.sqrMagnitude > maxSpeed * maxSpeed)
        {
            _limitedVelocity = _flatVelocity.normalized * maxSpeed;
            rb.linearVelocity = new Vector3(_limitedVelocity.x, _currentVelocity.y, _limitedVelocity.z);
        }
    }
    
    public void SetMaxSpeedServer(float newMaxSpeed)
    {
        if (!IsServer) return;
        
        MaxVelocity.Value = newMaxSpeed;
    }
    
    public float GetMaxSpeed() => MaxVelocity.Value;
    

    
}
