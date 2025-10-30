using UnityEngine;

public class GroundedState : State
{
    private readonly PlayerStateData _playerStateData;

    public readonly IdleState Idle;
    public readonly MovementState Movement;
    public readonly JumpState Jump;
    
    private readonly float _enterMovementThreshold = 0.1f;
    private readonly float _exitMovementThreshold = 0.05f; 
    private float _moveInputMagnitude;
    
    public GroundedState(HierarchicalStateMachine stateMachine, State parent, PlayerStateData data) : base(stateMachine, parent)
    {
        _playerStateData = data;
        Idle = new IdleState(stateMachine, this, data);
        Movement = new MovementState(stateMachine, this, data);
        Jump = new JumpState(stateMachine, this, data);
        
        AddActivity(new DelayActivationActivity { delaySeconds = 0.1f  });
    }
    
    protected override void OnEnter() { }

    protected override State GetInitialState() => Idle;

    protected override State GetTransition()
    {
        if (_playerStateData.isJumping)
        {
            _playerStateData.isJumping = false;
            return Jump; 
        }
        
        if (!_playerStateData.groundCheck.IsGrounded.Value)
            return ((PlayerRoot)parent).Airborne;
        
        _moveInputMagnitude = _playerStateData.moveInput.magnitude;
        
        if (_moveInputMagnitude < _exitMovementThreshold)
            return Idle;
        
        if (_moveInputMagnitude > _enterMovementThreshold)
            return Movement;
        
        return null;
    }
}
