using UnityEngine;

public class IdleState : State
{
    readonly PlayerStateData _playerStateData;
    private const float _threshold = 0.01f;
    
    public IdleState(HierarchicalStateMachine stateMachine, State parent, PlayerStateData data) : base(stateMachine, parent)
    {
        _playerStateData = data;
    }

    protected override void OnUpdate(float deltaTime)
    {
        _playerStateData.playerMovement.Movement();
    }
    
    protected override State GetTransition() 
    {
        return Mathf.Abs(_playerStateData.moveInput.x) > _threshold ? ((GroundedState)parent).Movement : null;
    }
}
