using Unity.Netcode;
using UnityEngine;

public class PlayerJump : NetworkBehaviour
{
    
    [SerializeField] private Rigidbody rb;
    [SerializeField] private GroundCheck groundCheck;
    [SerializeField] private InputReader inputReader;
    
    [SerializeField] private float jumpForce;
    
    private bool _isJumping;
    public bool IsJumping => _isJumping; 
    
    [Rpc(SendTo.Server, RequireOwnership = false)]
    public void SendJumpRequestServerRpc()
    {
        _isJumping = false;
        
        if (!groundCheck.IsGrounded.Value) return;
        
        rb.angularVelocity = new Vector3(rb.angularVelocity.x, 0, rb.angularVelocity.z);
        rb.AddForce(transform.up * jumpForce, ForceMode.Impulse);
        _isJumping = true;
    }
    
}
