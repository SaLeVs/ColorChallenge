using System;
using Unity.Netcode;
using UnityEngine;

public class PlayerController : NetworkBehaviour
{
    [SerializeField] private InputReader inputReader;
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private PlayerJump playerJump;
    [SerializeField] private Animator animator;
    
    private StateMachine stateMachine;
    private Vector2 _movementInput;
    private Quaternion _orientation;
    private bool _isSprinting;
    
    private MovementState movementState;
    private JumpState _jumpState;
    
    public override void OnNetworkSpawn()
    {
        if (!IsOwner) return;
        
        inputReader.OnMoveEvent += PlayerControls_OnMoveEvent;
        inputReader.OnSprintEvent += PlayerControls_OnSprintEvent;
        inputReader.OnJumpEvent += PlayerControls_OnJumpEvent;
        
        stateMachine = GetComponent<StateMachine>();
        
        movementState = new MovementState(this, _movementInput,_isSprinting, animator);
        _jumpState = new JumpState(this, animator);
        
        Any(movementState, _jumpState, new FunctionPredicated(() => playerJump.IsJumping));
        At(_jumpState, movementState, new FunctionPredicated(() => !playerJump.IsJumping));
        
        stateMachine.SetState(movementState);
    }

    private void PlayerControls_OnMoveEvent(Vector2 movementInput)
    {
        _movementInput = movementInput.normalized;
        movementState.SetMovement(_movementInput, _isSprinting);
    }
    
    private void PlayerControls_OnSprintEvent(bool isSprinting)
    {
        Debug.Log($"Sprint Event: {isSprinting}");
        
        _isSprinting = isSprinting;
        movementState.SetMovement(_movementInput, _isSprinting);
    }
    
    private void PlayerControls_OnJumpEvent(bool isJumping)
    {
        if (!isJumping) return;
        
       stateMachine.SetState(_jumpState);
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
