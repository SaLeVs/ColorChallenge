using Unity.Netcode;
using UnityEngine;

public class PlayerController : NetworkBehaviour
{
    [SerializeField] private InputReader inputReader;
    [SerializeField] private Animator animator;
    
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private PlayerJump playerJump;
    [SerializeField] private PlayerDash playerDash;
    
    [SerializeField] private StateMachine stateMachine;

    
    public Vector2 MovementInput => _movementInput;
    public bool IsSprinting => _isSprinting;
    public bool IsDashing => _isDashing;
    
    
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
        
        
        //_movementState = new MovementState(this, animator);
        // _jumpState = new JumpState(this, animator);
       // _dashState = new DashState(this, animator);
        
       // At(_movementState, _jumpState, new FunctionPredicated(() => playerJump.IsJumping));
       //At(_jumpState, _movementState, new FunctionPredicated(() => !playerJump.IsJumping));
        
       // At(_movementState, _dashState, new FunctionPredicated(() => _isDashing));
       // At(_dashState, _movementState, new FunctionPredicated(() => !_isDashing));
        
       // stateMachine.SetState(_movementState);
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
