using UnityEngine;

public class DashState : BaseState
{
    private PlayerDash playerDash;
    
    public DashState(PlayerController playerController, Animator animator) : base(playerController, animator)
    {
        playerDash = playerController.GetComponent<PlayerDash>();
    }
    
    public override void OnEnter()
    {
        if (!playerDash.IsOwner) return;
        
        Debug.Log("DashState");
        playerDash.SendDashRequestServerRpc(playerController.DashDirection);
    }
}
