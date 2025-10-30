using Unity.Netcode;
using UnityEngine;

public class PlayerMovement : NetworkBehaviour
{
    [SerializeField] private float walkSpeed;
    [SerializeField] private float sprintSpeed;
    [SerializeField] private float rotationSpeed;
    [SerializeField] private float airMovementSpeedMultiplier;
    [SerializeField] private float smoothMovementTime;
    [SerializeField] private float groundDrag;
    
    
    public Vector3 MovementDirection => _moveDirection;
    private Vector3 _moveDirection;
    private float _currentMovementSpeed;
    
    private bool _canMove;
    private bool _lastGroundedState;
    private PlayerStateData _playerStateData;
    private PlayerContext _playerContext;
    

    public void SetStateData(PlayerStateData playerData) => _playerStateData = playerData;
    public void SetPlayerContext(PlayerContext context) => _playerContext = context;
    
    
    
    public void Movement(float deltaTime)
    {
        if (!_canMove)
        {
            StopMovement(deltaTime);
            return;
        }
        
        ChangeGroundDrag(_playerContext.groundCheck.IsGrounded.Value);
        
        if (_playerStateData == null || _playerContext == null) return;
        
        _moveDirection = _playerContext.orientation.forward * _playerStateData.moveInput.y + _playerContext.orientation.right * _playerStateData.moveInput.x;
            
        _currentMovementSpeed = _playerStateData.isSprinting ? sprintSpeed : walkSpeed;
        _playerContext.speedController.SetMaxSpeedServer(_currentMovementSpeed);
        
        if (_moveDirection.sqrMagnitude > 0.01f)
        {
            Quaternion targetRot = Quaternion.LookRotation(_moveDirection.normalized);
            _playerContext.gfx.rotation = Quaternion.Slerp(_playerContext.gfx.rotation, targetRot,deltaTime * rotationSpeed);
        }
        
        if (_playerStateData.groundCheck.IsGrounded.Value)
        {
            //rb.linearVelocity += _moveDirection * (_currentMovementSpeed * 10f * Time.fixedDeltaTime);
            _playerContext.rb.AddForce(_moveDirection * (_currentMovementSpeed * 10f), ForceMode.Force); 
        }
        else
        {
            //rb.linearVelocity += _moveDirection * (_currentMovementSpeed * 10f * airMovementSpeedMultiplier * Time.fixedDeltaTime);
            _playerContext.rb.AddForce(_moveDirection * (_currentMovementSpeed * 10f * airMovementSpeedMultiplier), ForceMode.Force); 
        } 
    }

    private void StopMovement(float deltaTime)
    {
        Vector3 velocity = _playerContext.rb.linearVelocity;
        Vector3 targetVelocity = new Vector3(0f, velocity.y, 0f);
        
        _playerContext.rb.linearVelocity = Vector3.Lerp(velocity, targetVelocity, deltaTime / smoothMovementTime);
        _playerContext.rb.angularVelocity = Vector3.Lerp(_playerContext.rb.angularVelocity, Vector3.zero, deltaTime / smoothMovementTime);
    }

    private void ChangeGroundDrag(bool isOnGround)
    {
        if (isOnGround == _lastGroundedState)
            return;
        
        _lastGroundedState = isOnGround;
        _playerContext.rb.linearDamping = isOnGround ? groundDrag : 0f;
    }
    
    public void EnableMovement() => _canMove = true;

    public void DisableMovement()
    {
        _canMove = false;
    }
    
}
