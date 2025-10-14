using System;
using Unity.Netcode;
using UnityEngine;

public class PlayerController : NetworkBehaviour
{
    [SerializeField] private InputReader inputReader;
    [SerializeField] private Animator animator;
    
    private StateMachine stateMachine;
    private Vector2 _movementInput;
    private Vector3 _orientation;
    
    public override void OnNetworkSpawn()
    {
        if (!IsOwner) return;
          
        inputReader.OnJumpEvent += PlayerControls_OnJumpEvent;
        inputReader.OnMoveEvent += PlayerControls_OnMoveEvent;
        
        stateMachine = new StateMachine();
        
        var walkState = new WalkState(this, _movementInput, _orientation,  animator);
        var jumpState = new JumpState(this, animator);
        
        
    }

    private void PlayerControls_OnMoveEvent(Vector2 movementInput)
    {
        _movementInput = movementInput.normalized;
        stateMachine.SetState(new WalkState(this, _movementInput, _orientation, animator));
    }


    private void PlayerControls_OnJumpEvent(bool isJumping)
    {
        if (!isJumping) return;
        
        stateMachine.SetState(new JumpState(this, animator));
    }
    
    
    private void At(IState from, IState target, IPredicated predicated)
    {
        stateMachine.AddTransition(from, target, predicated);
    }

    private void Any(IState from, IState target, IPredicated predicated)
    {
        stateMachine.AddAnyTransition(target, predicated);
    }
}
