using TMPro;
using Unity.Netcode;
using UnityEngine;

public class PlayerDebugCanvas : NetworkBehaviour
{
    [SerializeField] private Rigidbody rb;
    [SerializeField] private GroundCheck groundCheck;
    [SerializeField] private VelocityController velocityController;

    
    [SerializeField] private TextMeshProUGUI rigidbodyVelocityText;
    [SerializeField] private TextMeshProUGUI isGroundedText;
    [SerializeField] private TextMeshProUGUI maxSpeedText;
    [SerializeField] private TextMeshProUGUI currentSpeedText;
    [SerializeField] private TextMeshProUGUI fixedDeltaTimeText;
    [SerializeField] private TextMeshProUGUI groundDragText;


    public override void OnNetworkSpawn()
    {
        rigidbodyVelocityText.text = "";
        isGroundedText.text = "";
        maxSpeedText.text = "";
        currentSpeedText.text = "";
        fixedDeltaTimeText.text = "";
        groundDragText.text = "";
    }

    private void Update()
    {
        if (!IsOwner) return;
            
        rigidbodyVelocityText.text = $"Rigidbody Velocity: {rb.linearVelocity.magnitude:F2}";
        isGroundedText.text = $"GroundCheck: {groundCheck.IsGrounded.Value}";
        maxSpeedText.text = $"Max Speed: {velocityController.GetMaxSpeed():F2}";
        currentSpeedText.text = $"Current Speed: {velocityController.GetCurrentSpeed():F2}";
        fixedDeltaTimeText.text = $"Fixed Delta Time: {Time.fixedDeltaTime:F2}";
        groundDragText.text = $"Ground Drag: {rb.linearDamping:F2}";
        
    }
}
