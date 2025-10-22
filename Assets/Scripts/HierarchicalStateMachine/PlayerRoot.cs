using UnityEngine;

public class PlayerRoot : State
{
    public readonly GroundedState Grounded;
    public readonly AirborneState Airborne;
    
    private readonly PlayerStateData _playerStateData;
    
    public PlayerRoot(HierarchicalStateMachine stateMachine, PlayerStateData data) : base(stateMachine, null)
    {
        _playerStateData = data;
        Grounded = new GroundedState(stateMachine, this, data);
        Airborne = new AirborneState(stateMachine, this, data);
    }
    
    protected override State GetInitialState() => Grounded;
    protected override State GetTransition() => _playerStateData.isGrounded ? null : Airborne;
}