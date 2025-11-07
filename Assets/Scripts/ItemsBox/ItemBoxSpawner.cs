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

    [Space(10)]
    
    [SerializeField] private Vector2 xSpawnRange;
    [SerializeField] private Vector2 ySpawnRange;
    [SerializeField] private Vector2 zSpawnRange;

    private Vector3 _itemBoxHalfExtents;
    private Collider[] _itemBoxBuffer = new Collider[1];
    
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
        float x;
        float y;
        float z;

        while (true)
        {
            x = Random.Range(xSpawnRange.x, xSpawnRange.y);
            y = Random.Range(ySpawnRange.x, ySpawnRange.y);
            z = Random.Range(zSpawnRange.x, zSpawnRange.y);
            
            Vector3 spawnPosition = new Vector3(x, y, z);

            int collidersNumber = Physics.OverlapBoxNonAlloc(spawnPosition, _itemBoxHalfExtents, _itemBoxBuffer,Quaternion.identity,layerMask);
            
            if (collidersNumber == 0)
            {
                return spawnPosition;
            }
            
        }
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
