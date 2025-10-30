using Unity.Netcode;
using UnityEngine;

public class VelocityController : NetworkBehaviour
{
    [SerializeField] private float maxSpeed;
    
    private Vector3 _flatVelocity;
    private Vector3 _limitedVelocity;
    private PlayerContext _playerContext;

    public void SetPlayerContext(PlayerContext context) => _playerContext = context;
    
    
    private void FixedUpdate()
    {
        SpeedControl();
    }
    
    public void SetMaxSpeed(float newMaxSpeed)
    {
        maxSpeed = newMaxSpeed;
    }
    
    
    private void SpeedControl()
    {
        _flatVelocity = new Vector3(_playerContext.rb.linearVelocity.x, 0f, _playerContext.rb.linearVelocity.z);
        
        if(_flatVelocity.magnitude > maxSpeed)
        {
            _limitedVelocity = _flatVelocity.normalized * maxSpeed;
            _playerContext.rb.linearVelocity = new Vector3(_limitedVelocity.x, _playerContext.rb.linearVelocity.y, _limitedVelocity.z);
        }
    }
    
    public float GetMaxSpeed() => maxSpeed;
    public float GetCurrentSpeed() => _flatVelocity.magnitude;
}
