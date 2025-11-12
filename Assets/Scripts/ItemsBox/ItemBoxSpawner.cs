using System.Collections;
using Sortify;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;

public class ItemBoxSpawner : NetworkBehaviour
{
    [BetterHeader("References")]
    [SerializeField] private GameObject itemBoxPrefab;
    [SerializeField] private Transform spawnItemHolder;

    [BetterHeader("Settings")] 
    [SerializeField] private float itemBoxResetTime;
        
    private Coroutine _itemBoxResetCoroutine;
    private WaitForSeconds _itemBoxResetWaitForSeconds;
    private bool _isBoxesSpawned;
    
    
    public override void OnNetworkSpawn()
    {
        _itemBoxResetWaitForSeconds = new WaitForSeconds(itemBoxResetTime);
        
        if (!IsServer) return;
        
        GameManager.OnGameStart += GameManager_OnGameStart;
    }

    private void GameManager_OnGameStart()
    {
        if (!IsServer) return;
        if (_isBoxesSpawned) return;
        
        StartCoroutine(SpawnItemBoxCoroutine());
        _isBoxesSpawned = true;
    }

    private IEnumerator SpawnItemBoxCoroutine()
    {
        foreach (Transform spawnPoint in spawnItemHolder)
        {
            SpawnItemBox(spawnPoint);
            yield return null; 
        }
    }
    
    private void SpawnItemBox(Transform spawnPoint)
    {
        GameObject itemBoxInstance = ObjectPoolManager.SpawnObject(itemBoxPrefab, spawnPoint.position, spawnPoint.rotation);

        if (itemBoxInstance.TryGetComponent(out NetworkObject networkObject))
        {
            if (!networkObject.IsSpawned)
                networkObject.Spawn();
        }
        
        if (itemBoxInstance.TryGetComponent(out ItemBox itemBox))
        {
            itemBox.OnBoxCollected += ItemBox_OnBoxCollected;
            
            itemBox.ResetBox();
            itemBox.gameObject.SetActive(true);
        }
    }

    private void ItemBox_OnBoxCollected(ItemBox itemBox)
    {
        itemBox.OnBoxCollected -= ItemBox_OnBoxCollected;
    
        if (itemBox.TryGetComponent(out NetworkObject netObj) && netObj.IsSpawned)
        {
            itemBox.ResetBox();
            NetworkObjectReference itemBoxRef = netObj;
            ResetItemBoxClientRpc(itemBoxRef);
        }
    }
    
    
    [Rpc(SendTo.ClientsAndHost)]
    private void ResetItemBoxClientRpc(NetworkObjectReference itemBoxRef)
    {
        if (!itemBoxRef.TryGet(out NetworkObject netObj)) return;
        if (!netObj.TryGetComponent(out ItemBox itemBox)) return;
        
            
        StartCoroutine(ResetItemBoxCoroutine(itemBox));
    }
    
    
    private IEnumerator ResetItemBoxCoroutine(ItemBox itemBox)
    {
        bool isHost = NetworkManager.Singleton != null && NetworkManager.Singleton.IsHost;

        if (itemBox.TryGetComponent<NetworkTransform>(out var networkTransform) && !isHost)
        {
            networkTransform.enabled = false;
        }

        itemBox.SetActive(false);
        
        yield return _itemBoxResetWaitForSeconds;

        itemBox.OnBoxCollected -= ItemBox_OnBoxCollected;
        itemBox.OnBoxCollected += ItemBox_OnBoxCollected;

        itemBox.SetActive(true);

        if (itemBox.TryGetComponent(out networkTransform) && !isHost)
        {
            networkTransform.enabled = true;
        }
    }
    

    public override void OnNetworkDespawn()
    {
        if (!IsServer) return;
        
        GameManager.OnGameStart -= GameManager_OnGameStart;

        if (_itemBoxResetCoroutine != null)
        {
            StopCoroutine(_itemBoxResetCoroutine);
            _itemBoxResetCoroutine = null;
        }
        
    }
}
