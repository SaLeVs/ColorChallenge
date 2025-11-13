using System.Collections;
using Unity.Netcode;
using UnityEngine;

public class RespawnHandler : NetworkBehaviour
{
    [SerializeField] private NetworkObject playerPrefab;
    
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
            Debug.Log("Remove weapon server RPC");
        }
        
        StartCoroutine(KillPlayer(player));
        StartCoroutine(RespawnPlayer(player.OwnerClientId));
    }

    private IEnumerator KillPlayer(PlayerStateDriver player)
    {
        yield return new WaitForSeconds(0.3f);

        Destroy(player.gameObject);
        
    }
    
    private IEnumerator RespawnPlayer(ulong ownerClientId)
    {
        yield return new WaitForSeconds(3f);
        
        NetworkObject playerInstance = Instantiate(playerPrefab, SpawnPoint.GetRandomSpawnPos(), Quaternion.identity);
        playerInstance.SpawnAsPlayerObject(ownerClientId);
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
