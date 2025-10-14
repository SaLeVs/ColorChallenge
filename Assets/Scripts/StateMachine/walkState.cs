using UnityEngine;

public class walkState : BaseState
{
    public walkState(PlayerController playerController, Animator animator) : base(playerController, animator)
    {
        
    }
    
    public override void OnEnter()
    {
        animator.CrossFade(WalkHash, crossFadeDuration);
    }

    public override void OnFixedUpdate()
    {
        
    }
}
