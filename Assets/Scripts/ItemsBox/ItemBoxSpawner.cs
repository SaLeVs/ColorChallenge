using Sortify;
using Unity.Netcode;
using UnityEngine;

public class ItemBoxSpawner : NetworkBehaviour
{
    [BetterHeader("References")]
    [SerializeField] private GameObject itemBoxPrefab;

    [BetterHeader("Settings")] 
    [SerializeField] private int maxBox = 3;
    [SerializeField] private LayerMask layerMask;
    [SerializeField] private LayerMask groundMask;

    [Space(10)]
    
    [SerializeField] private Vector2 xSpawnRange;
    [SerializeField] private Vector2 ySpawnRange;
    [SerializeField] private Vector2 zSpawnRange;
    
    [SerializeField] private float raycastStartHeight = 0f;
    [SerializeField] private float raycastMaxDistance = 10f;
    
    private Vector3 _itemBoxHalfExtents;
    private Collider[] _itemBoxBuffer = new Collider[1];
    private const int MAX_SPAWN_ATTEMPTS = 30;
    
    private Vector3 _lastCandidate = Vector3.zero;
    private Vector3 _rayStart;
    private Vector3 _spawnPosition;
    
    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;

        if (itemBoxPrefab.TryGetComponent(out BoxCollider collider))
        {
            _itemBoxHalfExtents = collider.bounds.extents;
        }
        
        GameManager.OnGameStart += GameManager_OnGameStart;
        
    }

    private void SpawnItemBox()
    {
        GameObject itemBoxInstance = ObjectPoolManager.SpawnObject(itemBoxPrefab, GetRandomSpawnPosition(), Quaternion.identity);

        if (itemBoxInstance.TryGetComponent(out NetworkObject networkObject))
        {
            networkObject.Spawn();
        }
        
        if (itemBoxInstance.TryGetComponent(out ItemBox itemBox))
        {
            itemBox.ResetBox();
            itemBox.OnBoxCollected += ItemBox_OnBoxCollected;
        }
        
    }

    private void ItemBox_OnBoxCollected(ItemBox itemBox)
    {
        itemBox.ResetBox();
        itemBox.transform.position = GetRandomSpawnPosition();
        itemBox.gameObject.SetActive(true);
    }
    
    private Vector3 GetRandomSpawnPosition()
    {
        for (int attempt = 0; attempt < MAX_SPAWN_ATTEMPTS; attempt++)
        {
            float x = Random.Range(xSpawnRange.x, xSpawnRange.y);
            float z = Random.Range(zSpawnRange.x, zSpawnRange.y);

            _rayStart = new Vector3(x, raycastStartHeight, z);
            
            if (Physics.Raycast(_rayStart, Vector3.down, out RaycastHit hit, raycastMaxDistance, groundMask))
            {
                float y = hit.point.y + _itemBoxHalfExtents.y;
                _spawnPosition = new Vector3(x, y, z);
                _lastCandidate = _spawnPosition;

                int collidersNumber = Physics.OverlapBoxNonAlloc(_spawnPosition, _itemBoxHalfExtents, _itemBoxBuffer, Quaternion.identity, layerMask);
                
                if (collidersNumber == 0)
                {
                    return _spawnPosition;
                }
            }
            
        }
        
        return _lastCandidate;
    }
    
    private void GameManager_OnGameStart()
    {
        for (int i = 0; i < maxBox; i++)
        {
            SpawnItemBox();
        }
    }
    

    public override void OnNetworkDespawn()
    {
        if (!IsServer) return;
        
        GameManager.OnGameStart -= GameManager_OnGameStart;
        
    }
}
