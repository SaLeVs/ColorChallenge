using System;
using System.Linq;
using Unity.Netcode;
using UnityEngine;

public class PlayerStateDriver : NetworkBehaviour
{
    public PlayerStateData playerStateData = new PlayerStateData();
    public PlayerContext playerContext;
    
    [SerializeField] private GroundCheck groundCheck;
    [SerializeField] private Transform orientation;
    [SerializeField] private Rigidbody rb;
    [SerializeField] private Animator animator;
    [SerializeField] private InputReader inputReader;
    [SerializeField] private Transform gfx;
    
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
        if (!IsOwner) return;
        
        playerContext = new PlayerContext
        {
            orientation = orientation,
            rb = rb,
            groundCheck = groundCheck,
            speedController = playerSpeedController,
            gfx = gfx
        };
        
        _rootState = new PlayerRoot(null, playerStateData, playerContext);
        
        var stateMachineBuilder = new StateMachineBuilder(_rootState);
        
        
        _stateMachine = stateMachineBuilder.Build();
        
        inputReader.OnMoveEvent += PlayerControls_OnMoveEvent;
        inputReader.OnSprintEvent += PlayerControls_OnSprintEvent;
        inputReader.OnJumpEvent += PlayerControls_OnJumpEvent;
        inputReader.OnDashEvent += PlayerControls_OnDashEvent;
        
        playerStateData.playerMovement = playerMovement;
        playerStateData.playerDash = playerDash;
        playerStateData.playerJump = playerJump;
        playerStateData.groundCheck = groundCheck;
        
        playerMovement.SetStateData(playerStateData);
        playerMovement.SetPlayerContext(playerContext);
    }
    
    private void PlayerControls_OnDashEvent(bool isDashing)
    {
        playerStateData.isDashing = isDashing; ;
    }

    private void PlayerControls_OnMoveEvent(Vector2 movementInput)
    {
        playerStateData.moveInput = movementInput;
    }
    
    private void PlayerControls_OnSprintEvent(bool isSprinting)
    {
        playerStateData.isSprinting = isSprinting;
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
        
        if (!IsOwner) return;
        
        playerContext.orientation = orientation;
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

    public override void OnNetworkDespawn()
    {
        if (!IsOwner) return;
        
        inputReader.OnMoveEvent += PlayerControls_OnMoveEvent;
        inputReader.OnSprintEvent += PlayerControls_OnSprintEvent;
        inputReader.OnJumpEvent += PlayerControls_OnJumpEvent;
        inputReader.OnDashEvent += PlayerControls_OnDashEvent;
    }

    
}

[Serializable]
public class PlayerStateData
{
    public Vector2 moveInput;
    public Vector3 moveDirection;
    
    public bool isDashing;
    public bool isJumping;
    public bool  isSprinting;
    
    public PlayerMovement playerMovement;
    public PlayerJump playerJump;
    public PlayerDash playerDash;
    public GroundCheck groundCheck;
}

public class PlayerContext
{
    public Transform orientation;
    public Rigidbody rb;
    public GroundCheck groundCheck;
    public SpeedController speedController;
    public Transform gfx;
}
