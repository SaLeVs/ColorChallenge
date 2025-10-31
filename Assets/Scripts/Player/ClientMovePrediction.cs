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
    
    private Scene _simulationScene;
    private PhysicsScene _physicsScene;
    private GameObject _simRbGO;
    private Rigidbody _simulationRigidbody;
    
    public void SetPlayerData(PlayerStateData playerStateData) => _playerStateData = playerStateData;
    
    private void Awake()
    {
        _tickTime = 1f / tickRate;
        
        CreatePredictionScene();
        
    }
    
    private void CreatePredictionScene()
    {
        var parameters = new CreateSceneParameters(LocalPhysicsMode.Physics3D);
        _simulationScene = SceneManager.CreateScene("PredictionPhysicsScene", parameters);
        _physicsScene = _simulationScene.GetPhysicsScene();

        _simRbGO = new GameObject("PredictionSim_RB");
        _simulationRigidbody = _simRbGO.AddComponent<Rigidbody>();
        _simulationRigidbody.useGravity = false;
        _simulationRigidbody.isKinematic = false;

        SceneManager.MoveGameObjectToScene(_simRbGO, _simulationScene);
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
        Vector3 movementVector = lastMovementData.movementDirection * _playerStateData.velocityController.GetCurrentSpeed();

        Vector3 correctPosition;
        
        if (_physicsScene.IsValid())
        {
            correctPosition = SimulateInIsolation(lastMovementData.position, movementVector, Time.fixedDeltaTime);
        }
        else
        {
            Physics.simulationMode = SimulationMode.Script;
            transform.position = lastMovementData.position;
            rb.linearVelocity = movementVector;
            Physics.Simulate(Time.fixedDeltaTime);
            correctPosition = transform.position;
            transform.position = startPosition;
            Physics.simulationMode = SimulationMode.FixedUpdate;
        }

        if (Vector3.Distance(correctPosition, currentMovementData.position) > maxPositionError)
        {
            Debug.Log($"[ClientMovePrediction] position error: {Vector3.Distance(correctPosition, currentMovementData.position)}");
        }
    }
    
    [Rpc(SendTo.Server)]
    private void MovementServerRpc(MovementData currentMovementData, MovementData lastMovementData)
    {
        ValidateMovement(currentMovementData, lastMovementData);
    }

    

    private void UnloadPredictionScene()
    {
        if (_simulationScene.IsValid())
        {
            if (_simRbGO != null) GameObject.Destroy(_simRbGO);
            SceneManager.UnloadSceneAsync(_simulationScene);
        }
    }

    private Vector3 SimulateInIsolation(Vector3 startPosition, Vector3 linearVelocity, float deltaTime)
    {
        if (!_physicsScene.IsValid() || _simulationRigidbody == null) return startPosition;

        _simulationRigidbody.transform.position = startPosition;
        _simulationRigidbody.linearVelocity = linearVelocity;

        _physicsScene.Simulate(deltaTime);

        return _simulationRigidbody.transform.position;
    }
    
    public override void OnNetworkDespawn()
    {
        UnloadPredictionScene();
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