using UnityEngine;

public class MovementState : State
{
    readonly PlayerStateData _playerStateData;
    private const float _threshold = 0.01f;
    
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
        
        return Mathf.Abs(_playerStateData.moveInput.x) <= _threshold ? ((GroundedState)parent).Idle : null;
    }
}
