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
    
    private HierarchicalStateMachine _stateMachine;
    private State _rootState;
    private String _lastPath;
    
    public override void OnNetworkSpawn()
    {
        if (!IsOwner) return;
        
        _rootState = new PlayerRoot(null, playerStateData);
        
        var stateMachineBuilder = new StateMachineBuilder(_rootState);
        _stateMachine = stateMachineBuilder.Build();
        
        
    }
    
    private void Update()
    {
        _stateMachine.Tick(Time.deltaTime);
        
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
    public float  walkSpeed;
    public float  runSpeed;
    public float  dashSpeed;
    public float  jumpForce;
    public bool  isRunning;
    public bool  isWalking;
    public bool isGrounded;
    public bool isDashing;
    public bool isJumping;
}
