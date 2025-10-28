using UnityEngine;

public class GroundedState : State
{
    private readonly PlayerStateData _playerStateData;

    public readonly IdleState Idle;
    public readonly MovementState Movement;
    public readonly JumpState Jump;
    public readonly DashState Dash;
    
    public GroundedState(HierarchicalStateMachine stateMachine, State parent, PlayerStateData data) : base(stateMachine, parent)
    {
        _playerStateData = data;
        Idle = new IdleState(stateMachine, this, data);
        Movement = new MovementState(stateMachine, this, data);
        Jump = new JumpState(stateMachine, this, data);
        Dash = new DashState(stateMachine, this, data);
        AddActivity(new DelayActivationActivity { delaySeconds = 0.1f  });
    }
    
    protected override void OnEnter()
    {
        Debug.Log("Entered Grounded State");
    }

    protected override State GetInitialState() => Idle;

    protected override State GetTransition()
    {
        if (!_playerStateData.isGrounded)
            return ((PlayerRoot)parent).Airborne;

        if (_playerStateData.isJumping)
        {
            _playerStateData.isJumping = false;
            return Jump; 
        }

        if (_playerStateData.isDashing)
        {
            return Dash;
        }
           
        
        return null;
    }
}
