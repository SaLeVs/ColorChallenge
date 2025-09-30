using Unity.Netcode;
using UnityEngine;

public class GroundCheck : NetworkBehaviour
{
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask whatIsGround;
    [SerializeField] private float height;

    public NetworkVariable<bool> IsGrounded { get; private set; } = new NetworkVariable<bool>();

    private void Update()
    {
        if(!IsServer) return;
        
        IsGrounded.Value = Physics.Raycast(groundCheck.position, Vector3.down, height, whatIsGround);
        
    }
    
}
