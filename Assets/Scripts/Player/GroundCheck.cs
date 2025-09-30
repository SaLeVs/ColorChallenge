using Unity.Netcode;
using UnityEngine;

public class GroundCheck : NetworkBehaviour
{
    [SerializeField] private Rigidbody rb;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask whatIsGround;
    [SerializeField] private float height;
    [SerializeField] private float groundDrag;

    public NetworkVariable<bool> IsGrounded { get; private set; } = new NetworkVariable<bool>();

    private void Update()
    {
        if(!IsServer) return;
        
        IsGrounded.Value = Physics.Raycast(groundCheck.position, Vector3.down, height, whatIsGround);
        
        if(IsGrounded.Value)
            rb.linearDamping = groundDrag;
        else
            rb.linearDamping = 0;
    }
    
}
