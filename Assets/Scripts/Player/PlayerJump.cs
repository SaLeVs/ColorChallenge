using System;
using Unity.Netcode;
using UnityEngine;

public class PlayerJump : NetworkBehaviour
{
    public static event Action<Vector3> OnPlayerJumpSound;
    [SerializeField] private Rigidbody rb;
    [SerializeField] private GroundCheck groundCheck;
    [SerializeField] private float jumpForce;
    
    private bool canJump;
    
    
    public void Jump()
    {
        if (!groundCheck.IsGrounded.Value) return;
        
        rb.angularVelocity = new Vector3(rb.angularVelocity.x, 0, rb.angularVelocity.z);
        OnPlayerJumpSound?.Invoke(transform.position);
        rb.AddForce(transform.up * jumpForce, ForceMode.Impulse);
    }
    
}
