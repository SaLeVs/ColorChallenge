using Unity.Netcode;
using UnityEngine;

public class PlayerController : NetworkBehaviour
{
    [SerializeField] private InputReader inputReader;
    [SerializeField] private Transform orientation;
    [SerializeField] private Animator animator;
    
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private PlayerJump playerJump;
    [SerializeField] private PlayerDash playerDash;
    
    [SerializeField] private StateMachine stateMachine;

    
    public Vector2 MovementInput => _movementInput;
    public bool IsSprinting => _isSprinting;
    public Vector3 DashDirection => _dashDirection;
    
    
    private Vector2 _movementInput;
    private Vector3 _dashDirection;
    private bool _isSprinting;
    private bool _isDashing;
    
    private Quaternion _orientation;
    
    private MovementState _movementState;
    private JumpState _jumpState;
    private DashState _dashState;
    
    public override void OnNetworkSpawn()
    {
        if (!IsOwner) return;
        
        inputReader.OnMoveEvent += PlayerControls_OnMoveEvent;
        inputReader.OnSprintEvent += PlayerControls_OnSprintEvent;
        inputReader.OnJumpEvent += PlayerControls_OnJumpEvent;
        inputReader.OnDashEvent += PlayerControls_OnDashEvent;
        
        _movementState = new MovementState(this, animator);
        _jumpState = new JumpState(this, animator);
        _dashState = new DashState(this, animator);
        
        At(_movementState, _jumpState, new FunctionPredicated(() => playerJump.IsJumping));
        At(_jumpState, _movementState, new FunctionPredicated(() => !playerJump.IsJumping));
        At(_movementState, _dashState, new FunctionPredicated(() => _isDashing));
        At(_dashState, _movementState, new FunctionPredicated(() => !_isDashing));
        
        stateMachine.SetState(_movementState);
    }

    private void PlayerControls_OnDashEvent(bool isDashing)
    {
        _isDashing = isDashing;
        Debug.Log($"isDashing: {isDashing}");
        
        if (!isDashing) return;
        
        Vector3 dashDirection = orientation.forward * _movementInput.y + orientation.right * _movementInput.x;

        if (dashDirection.sqrMagnitude < 0.1f)
        {
            dashDirection = orientation.forward;
        }
           
        dashDirection.Normalize();

        
        stateMachine.SetState(_dashState);
    }

    private void PlayerControls_OnMoveEvent(Vector2 movementInput)
    {
        _movementInput = movementInput.normalized;
    }
    
    private void PlayerControls_OnSprintEvent(bool isSprinting)
    {
        _isSprinting = isSprinting;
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
