using UnityEngine;

public class MovementState : State
{
    readonly PlayerStateData _playerStateData;
    
    public MovementState(HierarchicalStateMachine stateMachine, State parent, PlayerStateData data) : base(stateMachine, parent)
    {
        _playerStateData = data;
    }
    
    protected override void OnUpdate(float deltaTime)
    {
        _playerStateData.playerMovement.Movement();
    }
    
    protected override State GetTransition()
    {
        if (!_playerStateData.isGrounded) return ((PlayerRoot)parent).Airborne;
        
        return Mathf.Abs(_playerStateData.moveInput.x) <= 0.1f ? ((GroundedState)parent).Idle : null;
    }
}
