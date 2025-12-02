using System;
using Unity.Netcode;
using UnityEngine;
using Random = UnityEngine.Random;

public class CollectableSpawner : NetworkBehaviour
{
    public static event Action<Vector3> OnCollectableSound;
    
    [SerializeField] private RespawningCollectable collectablePrefab;
    [SerializeField] private int maxCollectables = 50;
    [SerializeField] private int collectableValue = 10;
    [SerializeField] private float collisionOffset = 2f;
    
    [SerializeField] private Vector2 xSpawnRange;
    [SerializeField] private Vector2 zSpawnRange;
    [SerializeField] private Vector2 ySpawnRange;
    
    [SerializeField] private LayerMask layerMask;
    
    private Vector3 _collectableHalfExtents;
    private Collider[] _collectableBuffer = new Collider[1];

    
    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;

        if (collectablePrefab.TryGetComponent(out BoxCollider collider))
        {
            _collectableHalfExtents = collider.bounds.extents * collisionOffset;
        }
        
        for (int i = 0; i < maxCollectables; i++)
        {
            SpawnCoin();
        }
    }

    private void SpawnCoin()
    {
        RespawningCollectable collectableInstance = ObjectPoolManager.SpawnObject(collectablePrefab, GetRandomSpawnPosition(), Quaternion.identity);
        collectableInstance.SetValue(collectableValue);
        collectableInstance.GetComponent<NetworkObject>().Spawn();

        collectableInstance.OnCollected += RespawningCollectable_OnCollected;
    }

    
    private void RespawningCollectable_OnCollected(RespawningCollectable collectableInstance)
    {
        OnCollectableSound?.Invoke(collectableInstance.transform.position);
        
        collectableInstance.transform.position = GetRandomSpawnPosition();
        collectableInstance.Reset();
    }
    private Vector3 GetRandomSpawnPosition()
    {
        float x;
        float y;
        float z;

        while (true)
        {
            x = Random.Range(xSpawnRange.x, xSpawnRange.y);
            y = Random.Range(ySpawnRange.x, ySpawnRange.y);
            z = Random.Range(zSpawnRange.x, zSpawnRange.y);
            
            Vector3 spawnPosition = new Vector3(x, y, z);

            int collidersNumber = Physics.OverlapBoxNonAlloc(spawnPosition, _collectableHalfExtents, _collectableBuffer,Quaternion.identity,layerMask);
            
            if (collidersNumber == 0)
            {
                return spawnPosition;
            }
            
        }
    }
}
