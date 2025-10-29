using UnityEngine;

public class AirborneState : State
{
    private readonly PlayerStateData _playerStateData;
    
    public AirborneState(HierarchicalStateMachine stateMachine, State parent, PlayerStateData data) : base(stateMachine, parent)
    {
        _playerStateData = data;
        
        AddActivity(new DelayActivationActivity { delaySeconds = 0.1f  });
    }

    protected override void OnEnter() { }
    

    protected override State GetTransition()
    {
        if (!_playerStateData.groundCheck.IsGrounded.Value)
            return ((PlayerRoot)parent).Airborne;
        else
            return ((PlayerRoot)parent).Grounded;
        
    }
}
