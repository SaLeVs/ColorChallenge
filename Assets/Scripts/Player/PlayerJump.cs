using Unity.Netcode;
using UnityEngine;

public class PlayerJump : NetworkBehaviour
{
    
    [SerializeField] private Rigidbody rb;
    [SerializeField] private GroundCheck groundCheck;
    [SerializeField] private InputReader inputReader;
    
    [SerializeField] private float jumpForce;
    
    
    private bool _readyToJump;

    
    public override void OnNetworkSpawn()
    {
        if (!IsOwner) return;
        
        inputReader.OnJumpEvent += InputReader_OnJumpEvent;
        groundCheck.IsGrounded.OnValueChanged += GroundCheck_OnValueChanged;
    }
    

    private void InputReader_OnJumpEvent(bool isJumping)
    {
        if (!isJumping) return;
        
        Jump();
    }

    private void Jump()
    {
        if (!_readyToJump) return;
        
        rb.angularVelocity = new Vector3(rb.angularVelocity.x, 0, rb.angularVelocity.z);
        rb.AddForce(transform.up * jumpForce, ForceMode.Impulse);
    }
    
    private void GroundCheck_OnValueChanged(bool previousValue, bool newValue)
    {
        _readyToJump = newValue;
    }
    

    public override void OnNetworkDespawn()
    {
        if (!IsOwner) return;

        inputReader.OnJumpEvent -= InputReader_OnJumpEvent;
        groundCheck.IsGrounded.OnValueChanged -= GroundCheck_OnValueChanged;
    }
}
