using UnityEngine;

public class MovementState : BaseState
{
    private PlayerMovement playerMovement;
    private Vector2 _movementInput;
    private bool _isSprinting;
    
    public MovementState(PlayerController playerController, Animator animator) : base(playerController, animator)
    {
        playerMovement = playerController.GetComponent<PlayerMovement>();
    }

    public override void OnUpdate()
    {
        if (!playerController.IsOwner) return;
        
        _movementInput = playerController.MovementInput;
        _isSprinting = playerController.IsSprinting;
        
        playerMovement.SendInputToServerRpc(_movementInput);
        playerMovement.SendIsSprintingToServerRpc(_isSprinting);
    }
    
    public override void OnFixedUpdate()
    {
        playerMovement.Movement();
    }
    
}
