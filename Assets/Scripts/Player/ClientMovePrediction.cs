using Unity.Netcode;
using UnityEngine;

public class ClientMovePrediction : NetworkBehaviour
{
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private int tickRate = 60;
    [SerializeField] private Rigidbody rb;
    
    private const int BUFFER_SIZE = 1024;
    private MovementData[] _clientMovementData = new MovementData[BUFFER_SIZE];
    
    private int _currentTick;
    private float _tickTime;
    private float _time;

    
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
        if(!IsClient || !IsOwner) return;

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
        }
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