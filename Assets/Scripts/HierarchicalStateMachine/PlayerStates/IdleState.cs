using UnityEngine;

public class IdleState : State
{
    readonly PlayerStateData _playerStateData;
    
    public IdleState(HierarchicalStateMachine stateMachine, State parent, PlayerStateData data) : base(stateMachine, parent)
    {
        _playerStateData = data;
    }

    protected override void OnEnter()
    {
        _playerStateData.playerMovement.DisableMovement();
    }
    
}
