using Unity.Netcode;
using UnityEngine;

public class VelocityController : NetworkBehaviour
{
    [SerializeField] private float maxSpeed;
    public NetworkVariable<float> MaxVelocity = new NetworkVariable<float>();
    
    private PlayerContext _playerContext;
    
    private Vector3 _flatVelocity;
    private Vector3 _limitedVelocity;
    private Vector3 _currentVelocity;


    public override void OnNetworkSpawn()
    {
        if (!IsOwner) return;
        
        MaxVelocity.Value = maxSpeed;
    }

    public void SetPlayerContext(PlayerContext context) => _playerContext = context;
    
    private void FixedUpdate()
    {
        if (IsServer || (IsOwner && !IsServer))
        {
            ApplySpeedClamp(MaxVelocity.Value);
        }

    }
    
    private void ApplySpeedClamp(float maxSpeed)
    {
        if (!IsSpawned || _playerContext == null || !_playerContext.rb) return;
        
        _currentVelocity = _playerContext.rb.linearVelocity;
        _flatVelocity = new Vector3(_currentVelocity.x, 0f, _currentVelocity.z);

        if (_flatVelocity.sqrMagnitude > maxSpeed * maxSpeed)
        {
            _limitedVelocity = _flatVelocity.normalized * maxSpeed;
            _playerContext.rb.linearVelocity = new Vector3(_limitedVelocity.x, _currentVelocity.y, _limitedVelocity.z);
        }
    }
    
    public void SetMaxSpeedServer(float newMaxSpeed)
    {
        if (!IsServer) return;
        
        MaxVelocity.Value = newMaxSpeed;
    }
    
    public float GetMaxSpeed() => MaxVelocity.Value;
}
