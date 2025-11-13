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
        
     private WaitForSeconds _resetDelay;
    private bool _boxesSpawned;

    
    public override void OnNetworkSpawn()
    {
        _resetDelay = new WaitForSeconds(itemBoxResetTime);

        if (!IsServer) return;

        GameManager.OnGameStart += OnGameStart;
    }

    private void OnGameStart()
    {
        if (!IsServer) return;
        if (_boxesSpawned) return;

        StartCoroutine(SpawnBoxes());
        _boxesSpawned = true;
    }

    private IEnumerator SpawnBoxes()
    {
        foreach (Transform spawnPoint in spawnItemHolder)
        {
            StartCoroutine(SpawnBox(spawnPoint));
            yield return null;
        }
    }

    private IEnumerator SpawnBox(Transform spawnPoint)
    {
        GameObject itemBoxInstance = ObjectPoolManager.SpawnObject(itemBoxPrefab, spawnPoint.position, spawnPoint.rotation);
        yield return null;

        if (!itemBoxInstance.TryGetComponent(out NetworkObject netObj)) yield break;
        if (!netObj.IsSpawned) netObj.Spawn();

        yield return null;

        if (itemBoxInstance.TryGetComponent(out ItemBox itemBox))
        {
            itemBox.ResetBox();
            itemBox.SetActive(true);
            itemBox.OnBoxCollected += OnBoxCollected;
        }
    }

    private void OnBoxCollected(ItemBox itemBox)
    {
        if (!IsServer) return;

        itemBox.OnBoxCollected -= OnBoxCollected;

        if (itemBox.TryGetComponent(out NetworkObject boxNetworkObject) && boxNetworkObject.IsSpawned)
        {
            if (boxNetworkObject.TryGetComponent(out NetworkTransform serverNetworkTransform))
            {
                serverNetworkTransform.enabled = false;
            }
            
            itemBox.ResetBox();
            ResetBoxClientRpc(boxNetworkObject);
        }
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void ResetBoxClientRpc(NetworkObjectReference boxNetworkObject)
    {
        if (!boxNetworkObject.TryGet(out NetworkObject networkObject)) return;
        if (!networkObject.TryGetComponent(out ItemBox itemBox)) return;

        StartCoroutine(ResetBoxRoutine(itemBox));
    }

    private IEnumerator ResetBoxRoutine(ItemBox itemBox)
    {
        if (itemBox.TryGetComponent(out NetworkTransform networkTransform))
        {
            if (itemBox.TryGetComponent(out NetworkObject netObj) && netObj.IsSpawned)
                networkTransform.enabled = false;
        }

        itemBox.SetActive(false);

        yield return _resetDelay;

        itemBox.OnBoxCollected -= OnBoxCollected;
        itemBox.OnBoxCollected += OnBoxCollected;

        itemBox.ResetBox();
        itemBox.SetActive(true);

        if (itemBox.TryGetComponent(out NetworkTransform networkTransformReenable))
        {
            if (itemBox.TryGetComponent(out NetworkObject netObjReenable) && netObjReenable.IsSpawned)
                networkTransformReenable.enabled = true;
        }
        
        
    }

    public override void OnNetworkDespawn()
    {
        if (!IsServer) return;

        GameManager.OnGameStart -= OnGameStart;
    }
}
