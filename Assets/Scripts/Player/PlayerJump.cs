using Unity.Netcode;
using UnityEngine;

public class PlayerJump : NetworkBehaviour
{
    [SerializeField] private Rigidbody rb;
    [SerializeField] private GroundCheck groundCheck;
    [SerializeField] private float jumpForce;
    
    private bool canJump;
    
    
    [Rpc(SendTo.Server, RequireOwnership = false)]
    public void SendJumpRequestServerRpc()
    {
        Debug.Log("[PlayerJump] Jump requested");
        if (!groundCheck.IsGrounded.Value) return;
        Debug.Log("[PlayerJump] Jump sucessuful");
        
        rb.angularVelocity = new Vector3(rb.angularVelocity.x, 0, rb.angularVelocity.z);
        rb.AddForce(transform.up * jumpForce, ForceMode.Impulse);
    }
    
}
