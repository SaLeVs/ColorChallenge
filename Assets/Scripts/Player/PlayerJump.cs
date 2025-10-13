using Unity.Netcode;
using UnityEngine;

public class PlayerJump : NetworkBehaviour
{
    
    [SerializeField] private Rigidbody rb;
    [SerializeField] private GroundCheck groundCheck;
    [SerializeField] private InputReader inputReader;
    
    [SerializeField] private float jumpForce;
    
    
    public override void OnNetworkSpawn()
    {
        if (!IsOwner) return;
        
        inputReader.OnJumpEvent += InputReader_OnJumpEvent;
    }
    
    
    private void InputReader_OnJumpEvent(bool isJumping)
    {
        if (!isJumping) return;
        
        SendJumpRequestServerRpc();
    }
    
    
    [Rpc(SendTo.Server, RequireOwnership = false)]
    private void SendJumpRequestServerRpc()
    {
        if (!groundCheck.IsGrounded.Value) return;
        
        rb.angularVelocity = new Vector3(rb.angularVelocity.x, 0, rb.angularVelocity.z);
        rb.AddForce(transform.up * jumpForce, ForceMode.Impulse);
    }
    
    
    public override void OnNetworkDespawn()
    {
        if (!IsOwner) return;

        inputReader.OnJumpEvent -= InputReader_OnJumpEvent;
    }
}
