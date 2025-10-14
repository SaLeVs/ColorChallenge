using UnityEngine;

public class MovementState : BaseState
{
    private PlayerMovement playerMovement;
    private Vector2 _movementInput;
    private bool _isSprinting;
    
    public MovementState(PlayerController playerController,Vector2 movementInput, bool isSprinting, Animator animator) : base(playerController, animator)
    {
        _movementInput = movementInput;
        _isSprinting = isSprinting;
        playerMovement = playerController.GetComponent<PlayerMovement>();
    }

    public override void OnUpdate()
    {
        if (!playerController.IsOwner) return;
        
        playerMovement.SendInputToServerRpc(_movementInput);
    }
    
    public override void OnFixedUpdate()
    {
        playerMovement.Movement();
    }
    
    public override void SetMovement(Vector2 movement, bool isSprinting)
    {
        _movementInput = movement;
        _isSprinting = isSprinting;
        playerMovement.SendIsSprintingToServerRpc(_isSprinting);
    }
    
}
