using UnityEngine;

public class AirborneState : State
{
    private readonly PlayerStateData _playerStateData;
    
    public AirborneState(HierarchicalStateMachine stateMachine, State parent, PlayerStateData data) : base(stateMachine, parent)
    {
        _playerStateData = data;
    }
    
    protected override void OnEnter()
    {
        Debug.Log("Entered Airborne State");
    }
}
