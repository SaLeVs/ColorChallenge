using UnityEngine;

public class MovementState : State
{
    readonly PlayerStateData _playerStateData;
    
    
    public MovementState(HierarchicalStateMachine stateMachine, State parent, PlayerStateData data) : base(stateMachine, parent)
    {
        _playerStateData = data;
    }
    
    protected override void OnEnter()
    {
        _playerStateData.playerMovement.EnableMovement();
    }

    protected override void OnExit()
    {
        _playerStateData.playerMovement.DisableMovement();
    }
}
