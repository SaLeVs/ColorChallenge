using System;
using System.Collections;
using Unity.Netcode;
using UnityEngine;

public class RespawnHandler : NetworkBehaviour
{
    public static event Action<Vector3> OnExplosionSound;
    [SerializeField] private PlayerStateDriver playerPrefab;
    [SerializeField] private GameObject explosionEffectPrefab;
    [SerializeField] private float keptCoinPercentage;
    
    private bool _gameFinished;
    
    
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
        Leaderboard.OnWinnerDeclared += Leaderboard_OnWinnerDeclared;
    }

    private void Leaderboard_OnWinnerDeclared()
    {
        _gameFinished = true;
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
        
    }

    private IEnumerator KillPlayer(PlayerStateDriver player)
    {
        SpawnExplosionClientRpc(player.transform.position, player.colorIndex.Value);
        yield return new WaitForEndOfFrame();
        
        int keptCoins = (int)(player.collectableWallet.totalCollectables.Value * (keptCoinPercentage / 100f));
        Destroy(player.gameObject);
        
        StartCoroutine(RespawnPlayer(player.OwnerClientId, keptCoins));
    }
    
    private IEnumerator RespawnPlayer(ulong ownerClientId, int keptCoins)
    {
        yield return new WaitForSeconds(1f);
        
        PlayerStateDriver playerInstance = Instantiate(playerPrefab, SpawnPoint.GetRandomSpawnPos(), Quaternion.identity);
        
        playerInstance.NetworkObject.SpawnAsPlayerObject(ownerClientId);
        playerInstance.collectableWallet.totalCollectables.Value += keptCoins;
    }
    
    [Rpc(SendTo.ClientsAndHost)]
    private void SpawnExplosionClientRpc(Vector3 position, int colorIndex)
    {
        OnExplosionSound?.Invoke(position);
        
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
        Leaderboard.OnWinnerDeclared -= Leaderboard_OnWinnerDeclared;
    }
}
