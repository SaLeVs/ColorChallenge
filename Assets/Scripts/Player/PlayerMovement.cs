using Unity.Netcode;
using UnityEngine;

public class PlayerMovement : NetworkBehaviour
{
    [SerializeField] private Rigidbody rb;
    [SerializeField] private Transform gfx;
    [SerializeField] private Transform orientation;
    [SerializeField] private GroundCheck groundCheck;
    [SerializeField] private SpeedController speedController;
    
    [SerializeField] private float walkSpeed;
    [SerializeField] private float sprintSpeed;
    [SerializeField] private float rotationSpeed;
    [SerializeField] private float groundLinearDrag;
    [SerializeField] private float airMovementSpeedMultiplier;
    
    public Vector3 MovementDirection => _moveDirection;
    
    private Vector3 _moveDirection;
    private Vector2 _serverMovementInput;
    private float _currentMovementSpeed;
    
    private bool _serverIsGrounded;
    private bool _serverIsSprinting;
    
    private bool canMove;

    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            groundCheck.IsGrounded.OnValueChanged += GroundCheck_OnValueChanged;
        }
    }
    
    private void GroundCheck_OnValueChanged(bool previousValue, bool newValue)
    {
        _serverIsGrounded = newValue;
        rb.linearDamping = _serverIsGrounded ? groundLinearDrag : 0f;
    }
    
    [Rpc(SendTo.Server, RequireOwnership = false)]
    public void SendInputToServerRpc(Vector2 movementInput)
    {
        _serverMovementInput = movementInput;
    }
    
    [Rpc(SendTo.Server, RequireOwnership = false)]
    public void SendIsSprintingToServerRpc(bool isSprinting)
    {
        _serverIsSprinting = isSprinting;
    }
    
    private void Update()
    {
        if (!IsOwner) return;
        
        SendOrientationToServerRpc(orientation.rotation);
    }
    

    [Rpc(SendTo.Server, RequireOwnership = false)]
    private void SendOrientationToServerRpc(Quaternion clientRotation)
    {
        orientation.rotation = clientRotation;
    }
    
    public void Movement()
    {
        if (!canMove) return;
        
        _moveDirection = orientation.forward * _serverMovementInput.y + orientation.right * _serverMovementInput.x;
        _currentMovementSpeed = _serverIsSprinting ? sprintSpeed : walkSpeed;
        speedController.SetMaxSpeedServer(_currentMovementSpeed);
        
        if (_moveDirection.sqrMagnitude > 0.01f)
        {
            Quaternion targetRot = Quaternion.LookRotation(_moveDirection.normalized);
            gfx.rotation = Quaternion.Slerp(gfx.rotation, targetRot, Time.deltaTime * rotationSpeed);
        }
        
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

    public void EnableMovement()
    {
        canMove = true;
    }
    
    public void DisableMovement()
    {
        canMove = false;
    }
    
    public override void OnNetworkDespawn()
    {
        if (IsServer)
        {
            groundCheck.IsGrounded.OnValueChanged -= GroundCheck_OnValueChanged;
        }
    }
}
