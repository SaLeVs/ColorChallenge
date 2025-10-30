using TMPro;
using Unity.Netcode;
using UnityEngine;

public class PlayerDebugCanvas : NetworkBehaviour
{
    [SerializeField] private Rigidbody rb;
    [SerializeField] private GroundCheck groundCheck;
    
    [SerializeField] private TextMeshProUGUI rigidbodyVelocityText;
    [SerializeField] private TextMeshProUGUI isGroundedText;
    
    
    private void Update()
    {
        if (!IsOwner) return;
            
        rigidbodyVelocityText.text = $"Rigidbody Velocity: {rb.linearVelocity.magnitude}";
        isGroundedText.text = $"GroundCheck: {groundCheck.IsGrounded.Value}";
    }
}
