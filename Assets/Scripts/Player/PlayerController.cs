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
    private bool _serverIsSprinting;
    
    private WalkState _walkState;
    private SprintState _sprintState;
    private JumpState _jumpState;
    
    public override void OnNetworkSpawn()
    {
        if (!IsOwner) return;
        
        inputReader.OnMoveEvent += PlayerControls_OnMoveEvent;
        inputReader.OnSprintEvent += PlayerControls_OnSprintEvent;
        inputReader.OnJumpEvent += PlayerControls_OnJumpEvent;
        
        stateMachine = GetComponent<StateMachine>();
        
        _walkState = new WalkState(this, _movementInput, animator);
        _sprintState = new SprintState(this, _serverIsSprinting, animator);
        _jumpState = new JumpState(this, animator);
        
        At(_walkState, _sprintState, new FunctionPredicated(() => _serverIsSprinting));
        At(_sprintState, _walkState, new FunctionPredicated(() => !_serverIsSprinting));
        Any(_walkState, _jumpState, new FunctionPredicated(() => playerJump.IsJumping));
        Any(_sprintState, _jumpState, new FunctionPredicated(() => playerJump.IsJumping));
        At(_jumpState, _walkState, new FunctionPredicated(() => !playerJump.IsJumping));
        At(_jumpState, _sprintState, new FunctionPredicated(() => !playerJump.IsJumping && Mathf.Approximately(playerMovement.CurrentMovementSpeed, playerMovement.SprintSpeed)));
        
        stateMachine.SetState(_walkState);
    }

    private void PlayerControls_OnMoveEvent(Vector2 movementInput)
    {
        _movementInput = movementInput.normalized;

        stateMachine.SetState(_walkState);
        _walkState.SetMovement(_movementInput);
    }
    
    private void PlayerControls_OnSprintEvent(bool isSprinting)
    {
        _serverIsSprinting = isSprinting;
        stateMachine.SetState(_sprintState);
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
