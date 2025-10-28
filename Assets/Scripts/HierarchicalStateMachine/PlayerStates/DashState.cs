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
        Debug.Log("On enter dash state");
        
        if (!_playerStateData.playerDash.IsOwner) return;
        
        _playerStateData.playerDash.SendDashRequestServerRpc(_playerStateData.isDashing, _playerStateData.moveInput);
        
        Debug.Log("Dashing player");
    }
    
    protected override State GetTransition()
    {
        if (!_playerStateData.isDashing)
        {
            if (_playerStateData.isGrounded)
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
