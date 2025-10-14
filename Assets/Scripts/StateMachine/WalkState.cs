using UnityEngine;

public class WalkState : BaseState
{
    private PlayerMovement playerMovement;
    private Vector2 _movementInput;
    
    public WalkState(PlayerController playerController,Vector2 movementInput, Animator animator) : base(playerController, animator)
    {
        _movementInput = movementInput;
        playerMovement = playerController.GetComponent<PlayerMovement>();
    }
    
    public override void OnEnter()
    {
        // animator.CrossFade(WalkHash, crossFadeDuration);
        Debug.Log($"ChangeState - Enter: WakState" );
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
    
    public override void SetMovement(Vector2 movement)
    {
        _movementInput = movement;
    }

    public override void OnExit()
    {
        Debug.Log($"ChangeState - Exit: WakState" );
    }
}
