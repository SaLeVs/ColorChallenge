using Unity.Netcode;
using UnityEngine;

public class PlayerMovement : NetworkBehaviour
{
    
    [SerializeField] private InputReader inputReader;
    [SerializeField] private Rigidbody rb;
    [SerializeField] private Transform orientation;
    [SerializeField] private GroundCheck groundCheck;
    
    [SerializeField] private float walkSpeed;
    [SerializeField] private float sprintSpeed;
    [SerializeField] private float groundLinearDrag;
    [SerializeField] private float airMovementSpeedMultiplier;
    
    private Vector3 _moveDirection;
    private Vector2 _movementInput;
    private Vector2 _serverMovementInput;
    
    private bool _serverIsSprinting;
    private float _currentMovementSpeed;
    
    private bool _serverIsGrounded;
    

    public override void OnNetworkSpawn()
    {
        if (!IsOwner) return;

        inputReader.OnMoveEvent += PlayerControls_OnMoveEvent;
        inputReader.OnSprintEvent += PlayerControls_OnSprintEvent;
        groundCheck.IsGrounded.OnValueChanged += GroundCheck_OnValueChanged;
    }

    private void PlayerControls_OnMoveEvent(Vector2 movementInput)
    {
        _movementInput = movementInput.normalized;
        SendInputToServerRpc(_movementInput, _serverIsSprinting);
    }
    
    private void PlayerControls_OnSprintEvent(bool isSprinting)
    {
        _serverIsSprinting = isSprinting;
        SendInputToServerRpc(_movementInput, _serverIsSprinting);
    }
    
    private void GroundCheck_OnValueChanged(bool previousValue, bool newValue)
    {
        SendGroundCheckToServerRpc(newValue);
        rb.linearDamping = _serverIsGrounded ? groundLinearDrag : 0f;
    }
    
    [Rpc(SendTo.Server, RequireOwnership = false)]
    private void SendInputToServerRpc(Vector2 movementInput, bool isSprinting)
    {
        _serverMovementInput = movementInput;
        _serverIsSprinting = isSprinting;
    }
    
    [Rpc(SendTo.Server, RequireOwnership = false)]
    private void SendGroundCheckToServerRpc(bool isPlayerGrounded)
    {
        _serverIsGrounded = isPlayerGrounded;
    }
    
    private void Update()
    {
        if (!IsOwner) return;

        SendInputToServerRpc(_movementInput, _serverIsSprinting);
    }
    
    private void FixedUpdate()
    {
        if (!IsServer) return;

        Movement();
    }
    
    private void Movement()
    {
        _moveDirection = orientation.forward * _serverMovementInput.y + orientation.right * _serverMovementInput.x;
        _currentMovementSpeed = _serverIsSprinting ? sprintSpeed : walkSpeed;
        Debug.Log($"Current Speed: {_currentMovementSpeed}, ServerMovementInput: {_serverMovementInput}, IsSprinting: {_serverIsSprinting}, IsGrounded: {_serverIsGrounded}");
        
        if (_serverIsGrounded)
        {
            //rb.linearVelocity += _moveDirection * (_currentMovementSpeed * 10f * Time.fixedDeltaTime);
            rb.AddForce(_moveDirection * (_currentMovementSpeed * 10f), ForceMode.Force); 
        }
        else
        {
            //rb.linearVelocity += _moveDirection * (_currentMovementSpeed * 10f * airMovementSpeedMultiplier * Time.fixedDeltaTime);
            rb.AddForce(_moveDirection * (_currentMovementSpeed * 10f * airMovementSpeedMultiplier), ForceMode.Force); 
        }
    }
    
    
    public override void OnNetworkDespawn()
    {
        if (!IsOwner) return;

        inputReader.OnMoveEvent -= PlayerControls_OnMoveEvent;
        inputReader.OnSprintEvent -= PlayerControls_OnSprintEvent;
        groundCheck.IsGrounded.OnValueChanged -= GroundCheck_OnValueChanged;
    }
}
