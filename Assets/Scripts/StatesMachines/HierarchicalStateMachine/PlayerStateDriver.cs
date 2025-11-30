using System;
using System.Linq;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

public class PlayerStateDriver : NetworkBehaviour
{
    public PlayerStateData _playerStateData;
    private PlayerContext _playerContext;
    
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
        Debug.Log($"OnNetworkSpawn invoked for OwnerClientId={OwnerClientId} IsOwner={IsOwner} IsServer={IsServer}");
        
        if (IsServer)
        {
            UserData userData = HostSingleton.Instance.GameManager.NetworkServer.GetUserDataByClientId(OwnerClientId);
            playerName.Value = userData.userName;
            colorIndex.Value = userData.colorIndex;
            OnPlayerSpawned?.Invoke(this);
            Debug.Log("Is server OnNetworkSpawn invoked");
        }

        Debug.Log($"Is not owner return {IsOwner}");
        
        if (!IsOwner) return;
        
        Debug.Log($"Is owner {IsOwner}");
        
        _playerContext = new PlayerContext();
        _playerStateData = new PlayerStateData();
        
        Debug.Log($"[PlayerStateDriver] Created PlayerContext/PlayerStateData for OwnerClientId={OwnerClientId} IsOwner={IsOwner} IsSpawned={IsSpawned}");
        
        InitializePlayerContext(_playerContext);
        playerVelocityController.SetPlayerContext(_playerContext);
        
        InitializePlayerData(_playerStateData);
        playerMovement.SetStateData(_playerStateData);
        playerMovement.SetPlayerContext(_playerContext);
        playerDash.SetPlayerContext(_playerContext);
        playerDash.SetStateData(_playerStateData);
        
        InitializePlayerStateMachine();
        InitializeInputs();
    }

    private void InitializePlayerData(PlayerStateData playerData)
    {
        playerData.playerMovement = playerMovement;
        playerData.playerDash = playerDash;
        playerData.playerJump = playerJump;
        playerData.groundCheck = groundCheck;
        playerData.velocityController = playerVelocityController;
    }
    
    private void UninitializePlayerData(PlayerStateData playerData)
    {
        playerData.playerMovement = null;
        playerData.playerDash = null;
        playerData.playerJump = null;
        playerData.groundCheck = null;
        playerData.velocityController = null;
    }
    

    private void InitializePlayerContext(PlayerContext context)
    {
        context.rb = rb;
        context.orientation = orientation;
        context.groundCheck = groundCheck;
        context.gfx = gfx;
    }
    
    private void UninitializePlayerContext(PlayerContext context)
    {
        context.rb = null;
        context.orientation = null;
        context.groundCheck = null;
        context.gfx = null;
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
        if (!IsOwner || !IsSpawned ||  _stateMachine == null) return;
        
        _playerContext.orientation = orientation;
        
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
        if (!IsSpawned || !IsOwner || _stateMachine == null) return;
        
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
        if (IsServer)
            OnPlayerDespawned?.Invoke(this);

        if (!IsOwner) return;
        
        inputReader.OnMoveEvent -= PlayerControls_OnMoveEvent;
        inputReader.OnSprintEvent -= PlayerControls_OnSprintEvent;
        inputReader.OnJumpEvent -= PlayerControls_OnJumpEvent;
        inputReader.OnDashEvent -= PlayerControls_OnDashEvent;
        inputReader.OnAimEvent -= PlayerControls_OnAimEvent;
            
        UninitializePlayerContext(_playerContext);
        UninitializePlayerData(_playerStateData);
        
        _stateMachine = null;
        _rootState = null;
        _lastPath = null;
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
