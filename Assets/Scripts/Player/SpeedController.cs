using Unity.Netcode;
using UnityEngine;

public class SpeedController : NetworkBehaviour
{
    [SerializeField] private float maxSpeed = 7f;
    [SerializeField] private Rigidbody rb;
    
    private Vector3 _flatVelocity;
    private Vector3 _limitedVelocity;
    
    void Update()
    {
        if (IsOwner)
        {
            Debug.Log("Current Speed: " + rb.linearVelocity.magnitude);
        }
        if (!IsServer) return;
        
        SpeedControl();
    }
    
    private void SpeedControl()
    {
        _flatVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        
        if(_flatVelocity.magnitude > maxSpeed)
        {
            _limitedVelocity = _flatVelocity.normalized * maxSpeed;
            rb.linearVelocity = new Vector3(_limitedVelocity.x, rb.linearVelocity.y, _limitedVelocity.z);
        }
    }
    
    public void SetMaxSpeedServer(float newMaxSpeed)
    {
        if (!IsServer) return;
        maxSpeed = newMaxSpeed;
    }
    
    public void SetMaxSpeedLocal(float newMaxSpeed)
    {
        if (!IsOwner) return;
        maxSpeed = newMaxSpeed;
    }
    
    public void SetMaxSpeed(float newMaxSpeed) => maxSpeed = newMaxSpeed;
    public float GetMaxSpeed() => maxSpeed;
}
