using Unity.Netcode;
using UnityEngine;

public class PlayerMovement : NetworkBehaviour
{
    
    [SerializeField] private InputReader inputReader;
    [SerializeField] private Rigidbody rb;
    [SerializeField] private Transform orientation;
    [SerializeField] private GroundCheck groundCheck;
    
    [SerializeField] private float movementSpeed;
    [SerializeField] private float groundLinearDrag;
    
    private Vector2 _movementInput;
    private Vector2 _serverMovementInput;
    
    private Vector3 _moveDirection;
    

    public override void OnNetworkSpawn()
    {
        if (!IsOwner) return;

        inputReader.OnMoveEvent += PlayerControls_OnMoveEvent;
        groundCheck.IsGrounded.OnValueChanged += GroundCheck_OnValueChanged;
    }
    
    
    private void PlayerControls_OnMoveEvent(Vector2 movementInput)
    {
        _movementInput = movementInput.normalized;
        SendInputToServerRpc(_movementInput);
    }

    [Rpc(SendTo.Server, RequireOwnership = false)]
    private void SendInputToServerRpc(Vector2 movementInput)
    {
        _serverMovementInput = movementInput;
    }
    
    private void FixedUpdate()
    {
        if (!IsServer) return;

        _moveDirection = orientation.forward * _serverMovementInput.y + orientation.right * _serverMovementInput.x;
        rb.linearVelocity += _moveDirection * (movementSpeed * 10f * Time.fixedDeltaTime);
        // rb.AddForce(_moveDirection * (movementSpeed * 10f), ForceMode.Force);
    }
    
    
    private void GroundCheck_OnValueChanged(bool previousValue, bool newValue)
    {
        if (!IsServer) return;

        rb.linearDamping = newValue ? groundLinearDrag : 0f;
    }
    
    
    public override void OnNetworkDespawn()
    {
        if (!IsOwner) return;

        inputReader.OnMoveEvent -= PlayerControls_OnMoveEvent;
        groundCheck.IsGrounded.OnValueChanged -= GroundCheck_OnValueChanged;
    }
}
