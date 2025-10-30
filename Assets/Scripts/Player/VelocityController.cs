using Unity.Netcode;
using UnityEngine;

public class VelocityController : NetworkBehaviour
{
    [SerializeField] private float maxSpeed = 7f;
    
    private Vector3 _flatVelocity;
    private Vector3 _limitedVelocity;
    private PlayerContext _playerContext;

    public void SetPlayerContext(PlayerContext context)
    {
        _playerContext = context;
    }
    
    void Update()
    {
        if (!IsServer) return;
        
        SpeedControl();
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
    
    public float GetMaxSpeed() => maxSpeed;
}
