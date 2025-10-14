using UnityEngine;

public class SprintState : BaseState
{
    private PlayerMovement playerMovement;
    private bool _isSprinting;
    
    public SprintState(PlayerController playerController, bool isSprinting, Animator animator) : base(playerController, animator)
    {
        _isSprinting = isSprinting;
        playerMovement = playerController.GetComponent<PlayerMovement>();
    }
    
    public override void OnEnter()
    {
        // animator.CrossFade(RunHash, crossFadeDuration);
        if (!playerController.IsOwner) return;
        
        _isSprinting = true;
        playerMovement.SendIsSprintingToServerRpc(_isSprinting);
        
        Debug.Log($"ChangeState - Enter: SprintState" );
    }

    public override void OnFixedUpdate()
    {
        playerMovement.Movement();
    }

    public override void OnExit()
    {
        if (!playerController.IsOwner) return;
        
        _isSprinting = false;
        playerMovement.SendIsSprintingToServerRpc(false);
        
        Debug.Log($"ChangeState - Exit: SprintState" );
    }
}
