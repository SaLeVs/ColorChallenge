using UnityEngine;

public class PlayerRoot : State
{
    public readonly GroundedState Grounded;
    public readonly AirborneState Airborne;
    public readonly DashState Dash;
    
    private readonly PlayerStateData _playerStateData;
    private readonly PlayerContext _playerContext;
    
    public PlayerRoot(HierarchicalStateMachine stateMachine, PlayerStateData data, PlayerContext context) : base(stateMachine, null)
    {
        _playerStateData = data;
        Dash = new DashState(stateMachine, this, data);
        Grounded = new GroundedState(stateMachine, this, data);
        Airborne = new AirborneState(stateMachine, this, data);
    }
    
    protected override State GetInitialState() => Grounded;
    protected override State GetTransition()
    {
        if (_playerStateData.isDashing)
            return Dash;
        
        return _playerStateData.groundCheck.IsGrounded.Value ? null : Airborne;
    }
}