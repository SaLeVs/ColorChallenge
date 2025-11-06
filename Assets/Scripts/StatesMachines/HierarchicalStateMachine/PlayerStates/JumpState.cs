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
        Debug.Log("[JumpState] Jump requested");
        
    }
    
    protected override State GetTransition()
    {
        return !_playerStateData.groundCheck.IsGrounded.Value ? ((PlayerRoot)parent).Airborne : null;
    }
}
