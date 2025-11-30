using System;
using System.Linq;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

public class PlayerStateDriver : NetworkBehaviour
{
    public PlayerStateData _playerStateData = new PlayerStateData();
    private PlayerContext _playerContext = new PlayerContext();
    
    public static event Action<PlayerStateDriver> OnPlayerSpawned;
    public static event Action<PlayerStateDriver> OnPlayerDespawned;
    
    [field: SerializeField] public Health playerHealth { get; private set; }
    [field: SerializeField] public CollectableWallet collectableWallet { get; private set; }
    
    public NetworkVariable<FixedString32Bytes> playerName = new NetworkVariable<FixedString32Bytes>();
    public NetworkVariable<int> colorIndex = new NetworkVariable<int>();
    
    [SerializeField] private Transform orientation;
    [SerializeField] private Rigidbody rb;
    [SerializeField] private Animator animator;
    [SerializeField] private InputReader inputReader;
    [SerializeField] private Transform gfx;
    
    
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private PlayerDash playerDash;
    [SerializeField] private PlayerJump playerJump;
    [SerializeField] private VelocityController playerVelocityController;
    [SerializeField] private GroundCheck groundCheck;
    
    //[SerializeField] private ClientMovePrediction clientMovePrediction;
    
    private HierarchicalStateMachine _stateMachine;
    private State _rootState;
    private String _lastPath;
    
    private Vector2 _lastMoveInput;
    private bool _lastSprintState;
    
    
    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            UserData userData = HostSingleton.Instance.GameManager.NetworkServer.GetUserDataByClientId(OwnerClientId);
            playerName.Value = userData.userName;
            colorIndex.Value = userData.colorIndex;
            OnPlayerSpawned?.Invoke(this);
        }
        
        if (!IsSpawned) return;

        InitializePlayerContext();
        playerVelocityController.SetPlayerContext(_playerContext);
        
        InitializePlayerData();
        playerMovement.SetStateData(_playerStateData);
        playerMovement.SetPlayerContext(_playerContext);
        playerDash.SetPlayerContext(_playerContext);
        playerDash.SetStateData(_playerStateData);
        
        if (!IsOwner) return;

        InitializePlayerStateMachine();
        InitializeInputs();
    }

    private void InitializePlayerData()
    {
        _playerStateData.playerMovement = playerMovement;
        _playerStateData.playerDash = playerDash;
        _playerStateData.playerJump = playerJump;
        _playerStateData.groundCheck = groundCheck;
        _playerStateData.velocityController = playerVelocityController;
    }

    private void InitializePlayerContext()
    {
        _playerContext.rb = rb;
        _playerContext.orientation = orientation;
        _playerContext.groundCheck = groundCheck;
        _playerContext.gfx = gfx;
    }

    private void InitializeInputs()
    {
        inputReader.OnMoveEvent += PlayerControls_OnMoveEvent;
        inputReader.OnSprintEvent += PlayerControls_OnSprintEvent;
        inputReader.OnJumpEvent += PlayerControls_OnJumpEvent;
        inputReader.OnDashEvent += PlayerControls_OnDashEvent;
        inputReader.OnAimEvent += PlayerControls_OnAimEvent;
    }
    
    private void InitializePlayerStateMachine()
    {
        _rootState = new PlayerRoot(null, _playerStateData);
        var stateMachineBuilder = new StateMachineBuilder(_rootState);
        _stateMachine = stateMachineBuilder.Build();
    }
    
    private void PlayerControls_OnDashEvent(bool isDashing)
    {
        _playerStateData.isDashing = isDashing; 
    }

    private void PlayerControls_OnMoveEvent(Vector2 movementInput)
    {
        _playerStateData.moveInput = movementInput;
    }
    
    private void PlayerControls_OnSprintEvent(bool isSprinting)
    {
        _playerStateData.isSprinting = isSprinting;
    }
    
    private void PlayerControls_OnJumpEvent(bool isJumping)
    {
        _playerStateData.isJumping = isJumping;
    }
    
    private void PlayerControls_OnAimEvent(bool isAiming)
    {
        _playerStateData.isAiming = isAiming;
    }
    
    private void Update()
    {
        if (!IsSpawned) return;
        
        _playerContext.orientation = orientation;
        
        
        if (!IsOwner) return;
        
        _stateMachine.Tick(Time.deltaTime);
        
        var path = StatePath(_stateMachine.rootState.Leaf());
        if (path != _lastPath)
        {
            //Debug.Log($"State changed to: {path}");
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
            //Debug.Log($"State changed to: {path}");
            _lastPath = path;
        }
    } 
    
    static string StatePath(State state)
    {
        return string.Join(" > ", state.PathToRoot().AsEnumerable().Reverse().Select(s => s.ToString()));
    }

    public override void OnNetworkDespawn()
    {
        Debug.Log("Call OnNetworkDespawn on PlayerStateDriver");
        if (IsServer)
        {
            OnPlayerDespawned?.Invoke(this);
        }
        
        
        _stateMachine = null;
        _rootState = null;
        _lastPath = null;
        
        playerMovement.SetStateData(null);
        playerMovement.SetPlayerContext(null);
        playerDash.SetPlayerContext(null);
        playerDash.SetStateData(null);
        
        _playerContext = null;
        _playerStateData = null;
        Debug.Log("Clean state machine references");
        
        if (!IsOwner) return;
        
        inputReader.OnMoveEvent -= PlayerControls_OnMoveEvent;
        inputReader.OnSprintEvent -= PlayerControls_OnSprintEvent;
        inputReader.OnJumpEvent -= PlayerControls_OnJumpEvent;
        inputReader.OnDashEvent -= PlayerControls_OnDashEvent;
        inputReader.OnAimEvent -= PlayerControls_OnAimEvent;
    }
}

[Serializable]
public class PlayerStateData
{
    public Vector2 moveInput;
    
    public bool isDashing;
    public bool isJumping;
    public bool  isSprinting;
    public bool isAiming;
    
    public PlayerMovement playerMovement;
    public PlayerJump playerJump;
    public PlayerDash playerDash;
    public GroundCheck groundCheck;
    public VelocityController velocityController;
}

public class PlayerContext
{
    public Transform orientation;
    public Rigidbody rb;
    public GroundCheck groundCheck;
    public Transform gfx;
}
