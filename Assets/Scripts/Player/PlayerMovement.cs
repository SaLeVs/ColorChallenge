using Unity.Netcode;
using UnityEngine;

public class PlayerMovement : NetworkBehaviour
{
    [SerializeField] private float walkSpeed;
    [SerializeField] private float sprintSpeed;
    [SerializeField] private float rotationSpeed;
    [SerializeField] private float groundLinearDrag;
    [SerializeField] private float airMovementSpeedMultiplier;
    
    private Vector3 _moveDirection;
    private float _currentMovementSpeed;
    
    private bool _canMove;
    private PlayerStateData _playerStateData;
    private PlayerContext _playerContext;

    public void SetStateData(PlayerStateData playerData) => _playerStateData = playerData;
    public void SetPlayerContext(PlayerContext context) => _playerContext = context;
    
    
    public void Movement()
    {
        if (!_canMove || _playerStateData == null || _playerContext == null) return;
        
        _moveDirection = _playerContext.orientation.forward * _playerStateData.moveInput.y + _playerContext.orientation.right * _playerStateData.moveInput.x;
        _playerStateData.moveDirection = _moveDirection;
            
        _currentMovementSpeed = _playerStateData.isSprinting ? sprintSpeed : walkSpeed;
        _playerContext.speedController.SetMaxSpeedServer(_currentMovementSpeed);
        
        if (_moveDirection.sqrMagnitude > 0.01f)
        {
            Quaternion targetRot = Quaternion.LookRotation(_moveDirection.normalized);
            _playerContext.gfx.rotation = Quaternion.Slerp(_playerContext.gfx.rotation, targetRot, rotationSpeed);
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

    public void EnableMovement() => _canMove = true;
    public void DisableMovement() => _canMove = false;
    
}
