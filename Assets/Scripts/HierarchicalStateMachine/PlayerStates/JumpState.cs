using UnityEngine;

public class JumpState : State
{
    private readonly PlayerStateData _playerStateData;
    public JumpState(HierarchicalStateMachine stateMachine, State parent, PlayerStateData data) : base(stateMachine, parent)
    {
        _playerStateData = data;
    }

    protected override void OnEnter()
    {
        if (!_playerStateData.playerJump.IsOwner) return;

        _playerStateData.playerJump.SendJumpRequestServerRpc();
        _playerStateData.isJumping = true;
    }
    
    protected override State GetTransition()
    {
        return !_playerStateData.isGrounded ? ((PlayerRoot)parent).Airborne : null;
    }
}
