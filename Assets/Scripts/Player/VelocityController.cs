using Unity.Netcode;
using UnityEngine;

public class VelocityController : NetworkBehaviour
{
    [SerializeField] private float maxSpeed;
    
    private NetworkVariable<float> _networkMaxSpeed = new NetworkVariable<float>();

    private Vector3 _flatVelocity;
    private Vector3 _limitedVelocity;
    private PlayerContext _playerContext;

    public void SetPlayerContext(PlayerContext context) => _playerContext = context;
    
    
    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            _networkMaxSpeed.Value = maxSpeed;
        }

    }
    private void FixedUpdate()
    {
        if (_playerContext?.rb == null) return;
        
        if (!IsClient) return;

        SpeedControl();
    }
    
    public void SetMaxSpeed(float newMaxSpeed)
    {
        if (IsServer)
        {
            _networkMaxSpeed.Value = newMaxSpeed;
        }
        else
        {
            SetMaxSpeedServerRpc(newMaxSpeed);
        }

    }
    
    [Rpc(SendTo.Server)]
    private void SetMaxSpeedServerRpc(float newMaxSpeed)
    {
        _networkMaxSpeed.Value = newMaxSpeed;
    }

    
    private void SpeedControl()
    {
        _flatVelocity = new Vector3(_playerContext.rb.linearVelocity.x, 0f, _playerContext.rb.linearVelocity.z);
        
        if (_flatVelocity.magnitude > _networkMaxSpeed.Value)
        {
            _limitedVelocity = _flatVelocity.normalized * _networkMaxSpeed.Value;
            _playerContext.rb.linearVelocity = new Vector3(_limitedVelocity.x, _playerContext.rb.linearVelocity.y, _limitedVelocity.z);
        }

    }
    
    public float GetMaxSpeed() => _networkMaxSpeed.Value;
    public float GetCurrentSpeed() => _flatVelocity.magnitude;
}
