using UnityEngine;

public class WalkState : BaseState
{
    private PlayerMovement playerMovement;
    private Vector2 _movementInput;
    
    public WalkState(PlayerController playerController, Vector2 movementInput, Vector3 orientation, Animator animator) : base(playerController, animator)
    {
        _movementInput = movementInput;
        playerMovement = playerController.GetComponent<PlayerMovement>();
    }
    
    public override void OnEnter()
    {
        animator.CrossFade(WalkHash, crossFadeDuration);
        playerMovement.SendInputToServerRpc(_movementInput);
    }

    public override void OnUpdate()
    {
        playerMovement.SendOrientationToServerRpc();
    }

    public override void OnFixedUpdate()
    {
        playerMovement.Movement();
    }
}
