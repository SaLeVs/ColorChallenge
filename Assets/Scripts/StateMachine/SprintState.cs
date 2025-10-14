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
        playerMovement.SendIsSprintingToServerRpc(_isSprinting);
    }
}
