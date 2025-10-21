using UnityEngine;

public class GroundedState : State
{
    
    private readonly PlayerStateData _playerStateData;
    
    public GroundedState(HierarchicalStateMachine stateMachine, State parent, PlayerStateData data) : base(stateMachine, parent)
    {
        _playerStateData = data;
    }
    
    protected override void OnEnter()
    {
        Debug.Log("Entered Grounded State");
    }

   
}
