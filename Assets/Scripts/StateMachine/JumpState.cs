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
        animator.CrossFade(JumpHash, crossFadeDuration);
        playerJump.SendJumpRequestServerRpc();
    }
}
