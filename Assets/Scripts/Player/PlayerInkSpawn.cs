using Unity.Netcode;
using UnityEngine;

public class PlayerInkSpawn : NetworkBehaviour
{
    [SerializeField] private GameObject inkPrefab;
    [SerializeField] private Transform inkSpawnPoint;
    [SerializeField] private float spawnThreshold = 2f;
    
    private Vector3 _lastSpawnPos;
    private float _distanceAccumulator = 0f;

    
    public override void OnNetworkSpawn()
    {
        _lastSpawnPos = transform.position;
        _distanceAccumulator = 0f;
    }

    private void Update()
    {
        if (!IsOwner) return;
        
        Vector3 current = transform.position;
        float frameDistance = Vector3.Distance(current, _lastSpawnPos);
        _distanceAccumulator += frameDistance;
        _lastSpawnPos = current;

        if (_distanceAccumulator >= spawnThreshold)
        {
            Vector3 spawnPos = inkSpawnPoint.position;
            RequestSpawnInkServerRpc(spawnPos);
            _distanceAccumulator -= spawnThreshold;
        }
    }
    
    [Rpc(SendTo.Server)]
    private void RequestSpawnInkServerRpc(Vector3 position)
    {
        GameObject spawned = ObjectPoolManager.SpawnObject(inkPrefab, position, Quaternion.identity, ObjectPoolManager.PoolType.GameObjects);
        RequestSpawnInkClientRpc(position);
    }
    
    [Rpc(SendTo.ClientsAndHost)]
    private void RequestSpawnInkClientRpc(Vector3 position)
    {
        if (IsServer) return;
        
        GameObject spawned = ObjectPoolManager.SpawnObject(inkPrefab, position, Quaternion.identity, ObjectPoolManager.PoolType.GameObjects);
    }
}
