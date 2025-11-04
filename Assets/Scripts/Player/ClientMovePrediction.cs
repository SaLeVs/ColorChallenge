using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ClientMovePrediction : NetworkBehaviour
{
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private Rigidbody rb;

    [SerializeField] private float maxPositionError = 0.5f;
    [SerializeField] private int tickRate = 60;

    private PlayerStateData _playerStateData;
    private const int BUFFER_SIZE = 1024;
    private MovementData[] _clientMovementData = new MovementData[BUFFER_SIZE];
    
    private int _currentTick;
    private float _tickTime;
    private float _time;
    
    
    public void SetPlayerData(PlayerStateData playerStateData) => _playerStateData = playerStateData;
    
    private void Awake()
    {
        _tickTime = 1f / tickRate;
        
    }
    

    private void Update()
    {
        _time += Time.deltaTime;
    }

    private void FixedUpdate()
    {
        if(!IsOwner) return;

        while (_time > _tickTime)
        {
            _currentTick++;
            _time -= _tickTime;
            
            playerMovement.Movement(_tickTime);
            
            _clientMovementData[_currentTick % BUFFER_SIZE] = new MovementData
            {
                tick = _currentTick,
                movementDirection = playerMovement.MovementDirection,
                position = transform.position
            };

            if (_currentTick < 2) return;
            
            if (IsHost)
            {
                ValidateMovement(_clientMovementData[_currentTick % BUFFER_SIZE], _clientMovementData[(_currentTick - 1) % BUFFER_SIZE]);
            }
            else
            {
                MovementServerRpc(_clientMovementData[_currentTick % BUFFER_SIZE], _clientMovementData[(_currentTick - 1) % BUFFER_SIZE]);
            }
        }
    }

    private void ValidateMovement(MovementData currentMovementData, MovementData lastMovementData)
    {
        if (!playerMovement.CanMove) return;
        
        Vector3 startPosition = transform.position;
        Vector3 moveVector = lastMovementData.movementDirection.normalized * _playerStateData.velocityController.GetCurrentSpeed();
        
        Physics.simulationMode = SimulationMode.Script;
        
        transform.position = lastMovementData.position;
        rb.linearVelocity = moveVector;
        
        Physics.Simulate(Time.fixedDeltaTime);
        
        Vector3 correctPosition = transform.position;
        transform.position = startPosition;
        Physics.simulationMode = SimulationMode.FixedUpdate;
        
        if (Vector3.Distance(correctPosition, currentMovementData.position) > maxPositionError)
        {
            Debug.LogWarning($"[ClientMovePrediction] Position error: {Vector3.Distance(correctPosition, currentMovementData.position)}");
        }
    }
    
    [Rpc(SendTo.Server)]
    private void MovementServerRpc(MovementData currentMovementData, MovementData lastMovementData)
    {
        ValidateMovement(currentMovementData, lastMovementData);
    }
    
}

[System.Serializable]
public class MovementData : INetworkSerializable
{
    public int tick;
    public Vector3 position;
    public Vector3 movementDirection;
    
    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
    {
        serializer.SerializeValue(ref tick);
        serializer.SerializeValue(ref position);
        serializer.SerializeValue(ref movementDirection);
    }
}