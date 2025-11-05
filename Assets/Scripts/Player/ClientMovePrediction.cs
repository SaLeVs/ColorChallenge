using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ClientMovePrediction : NetworkBehaviour
{
    [SerializeField] private GameObject playerPrefab;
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
        if (_playerStateData == null) return;
        
        var simScene = SimulationScene.Instance.SimulationUnityScene;
        if (!simScene.IsValid())
        {
            Debug.LogWarning("[ValidateMovement] Simulation scene invalid.");
            return;
        }

        var physicsScene = SimulationScene.Instance.PhysicsScene;
        var ghost = Instantiate(playerPrefab, lastMovementData.position, Quaternion.identity);
        
        //StripNetcodeComponents(ghost);
        
        SceneManager.MoveGameObjectToScene(ghost, simScene);
        
        var ghostRb = ghost.GetComponent<Rigidbody>();
        if (ghostRb == null)
        {
            ghostRb = ghost.AddComponent<Rigidbody>();
            ghostRb.isKinematic = false;
        }
        
        ghost.transform.position = lastMovementData.position;
        ghostRb.linearVelocity = Vector3.zero;
        ghostRb.angularVelocity = Vector3.zero;
        
        float speed = _playerStateData.velocityController.GetCurrentSpeed();
        Vector3 moveDir = lastMovementData.movementDirection.normalized;
        Vector3 predictedDisplacement = moveDir * (speed * _tickTime);
        
        ghostRb.MovePosition(ghostRb.position + predictedDisplacement);
        physicsScene.Simulate(_tickTime);
        
        Vector3 simulatedPosition = ghost.transform.position;
        float error = Vector3.Distance(simulatedPosition, currentMovementData.position);

        if (error > maxPositionError)
        {
            Debug.Log($"[ValidateMovement] ErrorPosition: {error:F3} > {maxPositionError:F3} (tick {currentMovementData.tick})");
        }

        Destroy(ghost);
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