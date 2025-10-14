using UnityEngine;

public class JumpState : BaseState
{
    private PlayerJump playerJump;
    
    public JumpState(PlayerController playerController, Animator animator) : base(playerController, animator)
    {
        playerJump = playerController.GetComponent<PlayerJump>();
    }
    
    public override void OnEnter()
    {
        // animator.CrossFade(JumpHash, crossFadeDuration);
        Debug.Log($"ChangeState - Enter: jumpState" );
        
        if (!playerJump.IsOwner) return;

        playerJump.SendJumpRequestServerRpc();
    }
    
    public override void OnExit()
    {
        Debug.Log($"ChangeState - Exit: jumpState" );
    }

}
