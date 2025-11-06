using UnityEngine;

public class DashState : State
{
    private readonly PlayerStateData _playerStateData;
    
    public DashState(HierarchicalStateMachine stateMachine, State parent, PlayerStateData data) : base(stateMachine, parent)
    {
        _playerStateData = data;
    }
    protected override void OnEnter()
    {
        if (!_playerStateData.playerDash.IsOwner) return;
        
        _playerStateData.playerDash.SendDashRequestServerRpc(_playerStateData.isDashing);
        Debug.Log($"[DashState] Dash requested{_playerStateData.isDashing}");
    }
    
    protected override State GetTransition()
    {
        if (!_playerStateData.isDashing)
        {
            if (_playerStateData.groundCheck.IsGrounded.Value)
            {
                return ((PlayerRoot)parent).Grounded;
            }
            else
            {
                return ((PlayerRoot)parent).Airborne;
            }
        }

        return null;
    }
}
