using Unity.Netcode;
using UnityEngine;

public class GroundCheck : NetworkBehaviour
{
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask whatIsGround;
    [SerializeField] private float height;

    public NetworkVariable<bool> IsGrounded { get; } = new NetworkVariable<bool>(
        false,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server);

    private bool _lastLocalGrounded;
    private bool _serverGrounded;
    private bool _grounded;
    private ulong _senderId;
    
    private void FixedUpdate()
    {
        if (!IsOwner) return;
        
        _grounded = Physics.Raycast(groundCheck.position, Vector3.down, height, whatIsGround);

        if (_grounded == _lastLocalGrounded) return;
            
        _lastLocalGrounded = _grounded;
        GroundCheckServerRpc(groundCheck.position, _grounded);
    }
    
    [ServerRpc(RequireOwnership = false)]
    private void GroundCheckServerRpc(Vector3 groundCheckPosition, bool isGrounded, ServerRpcParams rpcParams = default)
    {
        _senderId = rpcParams.Receive.SenderClientId;
        
        _serverGrounded = Physics.Raycast(groundCheckPosition, Vector3.down, height, whatIsGround);
        
        if (_serverGrounded != isGrounded)
        {
            Debug.LogWarning($"[GroundCheck] mismatch (client {_senderId} reported {isGrounded}) server computed {_serverGrounded}");
        }
        
        if (IsGrounded.Value != _serverGrounded)
        {
            IsGrounded.Value = _serverGrounded;
        }
    }
    
}
