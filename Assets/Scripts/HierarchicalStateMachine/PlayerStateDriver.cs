using System;
using System.Linq;
using Unity.Netcode;
using UnityEngine;

public class PlayerStateDriver : NetworkBehaviour
{
    public PlayerStateData playerStateData = new PlayerStateData();
    
    [SerializeField] private GroundCheck groundCheck;
    [SerializeField] private Transform orientation;
    [SerializeField] private Rigidbody rb;
    [SerializeField] private Animator animator;
    
    [SerializeField] private InputReader inputReader;
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private PlayerDash playerDash;
    [SerializeField] private PlayerJump playerJump;
    [SerializeField] private SpeedController playerSpeedController;
    
    private HierarchicalStateMachine _stateMachine;
    private State _rootState;
    private String _lastPath;
    
    private Vector2 _lastMoveInput;
    private bool _lastSprintState;
    
    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            groundCheck.IsGrounded.OnValueChanged += GroundCheck_OnValueChanged;
        }
        playerStateData.isGrounded.OnValueChanged += (prev, current) =>
        {
            playerStateData.isGrounded.Value = current;
        };
        
        if (!IsOwner) return;
        
        _rootState = new PlayerRoot(null, playerStateData);
        
        var stateMachineBuilder = new StateMachineBuilder(_rootState);
        _stateMachine = stateMachineBuilder.Build();
        
        inputReader.OnMoveEvent += PlayerControls_OnMoveEvent;
        inputReader.OnSprintEvent += PlayerControls_OnSprintEvent;
        inputReader.OnJumpEvent += PlayerControls_OnJumpEvent;
        inputReader.OnDashEvent += PlayerControls_OnDashEvent;
        
        playerStateData.playerMovement = playerMovement;
        playerStateData.playerDash = playerDash;
        playerStateData.playerJump = playerJump;
        
    }
    
    private void GroundCheck_OnValueChanged(bool previousValue, bool newValue)
    {
        playerStateData.isGrounded.Value = newValue;
    }
    
    private void PlayerControls_OnDashEvent(bool isDashing)
    {
        playerStateData.isDashing = isDashing; ;
    }

    private void PlayerControls_OnMoveEvent(Vector2 movementInput)
    {
        playerStateData.moveInput = movementInput;

        if (playerStateData.moveInput != _lastMoveInput)
        {
            playerMovement.SendInputToServerRpc(playerStateData.moveInput);
            _lastMoveInput = playerStateData.moveInput;
        }
    }
    
    private void PlayerControls_OnSprintEvent(bool isSprinting)
    {
        playerStateData.isSprinting = isSprinting;
        playerMovement.SendIsSprintingToServerRpc(playerStateData.isSprinting);
    }
    
    private void PlayerControls_OnJumpEvent(bool isJumping)
    {
        playerStateData.isJumping = isJumping;
    }
    
    private void Update()
    {
        if (!IsOwner) return;
        
        _stateMachine.Tick(Time.deltaTime);
        
        var path = StatePath(_stateMachine.rootState.Leaf());
        if (path != _lastPath)
        {
            Debug.Log($"State changed to: {path}");
            _lastPath = path;
        }
    }
    
    private void FixedUpdate()
    {
        if (!IsOwner) return;
        
        _stateMachine.FixedTick(Time.fixedDeltaTime);
        
        var path = StatePath(_stateMachine.rootState.Leaf());
        if (path != _lastPath)
        {
            Debug.Log($"State changed to: {path}");
            _lastPath = path;
        }
    }
    
    static string StatePath(State state)
    {
        return string.Join(" > ", state.PathToRoot().AsEnumerable().Reverse().Select(s => s.ToString()));
    }
    
}

[Serializable]
public class PlayerStateData
{
    public Vector2 moveInput;
    public bool isDashing;
    public bool isJumping;
    public bool  isSprinting;
    public PlayerMovement playerMovement;
    public PlayerJump playerJump;
    public PlayerDash playerDash;
    
    public NetworkVariable<bool> isGrounded = new NetworkVariable<bool>();
}
