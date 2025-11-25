using System.Collections;
using Unity.Netcode;
using UnityEngine;

public class RespawnHandler : NetworkBehaviour
{
    [SerializeField] private NetworkObject playerPrefab;
    [SerializeField] private GameObject explosionEffectPrefab;
    
    public override void OnNetworkSpawn()
    {
        if(!IsServer) return;
    
        PlayerStateDriver[] players = FindObjectsByType<PlayerStateDriver>(FindObjectsSortMode.None);

        foreach (PlayerStateDriver playerStateDriver in players)
        {
            PlayerStateDriver_OnPlayerSpawned(playerStateDriver);
        }
        
        PlayerStateDriver.OnPlayerSpawned += PlayerStateDriver_OnPlayerSpawned;
        PlayerStateDriver.OnPlayerDespawned += PlayerStateDriver_OnPlayerDespawned;
    }

    private void PlayerStateDriver_OnPlayerSpawned(PlayerStateDriver playerStateDriver)
    {
        playerStateDriver.playerHealth.OnDie += (health) => PlayerStateDriver_OnPlayerDie(playerStateDriver);
    }

    
    private void PlayerStateDriver_OnPlayerDie(PlayerStateDriver player)
    {
        if (player.TryGetComponent(out PlayerInventory inventory))
        {
            inventory.RequestRemoveWeaponServerRpc();
        }
        
        StartCoroutine(KillPlayer(player));
        StartCoroutine(RespawnPlayer(player.OwnerClientId));
    }

    private IEnumerator KillPlayer(PlayerStateDriver player)
    {
        SpawnExplosionClientRpc(player.transform.position, player.colorIndex.Value);
        yield return new WaitForEndOfFrame();

        Destroy(player.gameObject);
        
    }
    
    private IEnumerator RespawnPlayer(ulong ownerClientId)
    {
        yield return new WaitForSeconds(3f);
        
        NetworkObject playerInstance = Instantiate(playerPrefab, SpawnPoint.GetRandomSpawnPos(), Quaternion.identity);
        playerInstance.SpawnAsPlayerObject(ownerClientId);
    }
    
    [Rpc(SendTo.ClientsAndHost)]
    private void SpawnExplosionClientRpc(Vector3 position, int colorIndex)
    {
        GameObject playerExplosionInstance = ObjectPoolManager.SpawnObject(
            explosionEffectPrefab, position, Quaternion.identity, ObjectPoolManager.PoolType.GameObjects);

        if(playerExplosionInstance.TryGetComponent(out PlayerParticlesColor explosionColor))
        {
            explosionColor.SetParticlesColorByIndex(colorIndex);
        }
    }
    

    private void PlayerStateDriver_OnPlayerDespawned(PlayerStateDriver playerStateDriver)
    {
        playerStateDriver.playerHealth.OnDie -= (health) => PlayerStateDriver_OnPlayerDie(playerStateDriver);
    }


    public override void OnNetworkDespawn()
    {
        if(!IsServer) return;
        
        PlayerStateDriver.OnPlayerSpawned -= PlayerStateDriver_OnPlayerSpawned;
        PlayerStateDriver.OnPlayerDespawned -= PlayerStateDriver_OnPlayerDespawned;
    }
}
