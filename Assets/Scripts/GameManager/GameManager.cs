using Unity.Netcode;
using System;
using UnityEngine;

public class GameManager : NetworkBehaviour
{
    public static event Action OnGameStart;

    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;

        HostSingleton.Instance.GameManager.NetworkServer.OnPlayerSpawned += OnClientConnected;
        Leaderboard.OnWinnerDeclared += Leaderboard_OnWinnerDeclared;
    }

    private void OnClientConnected()
    {
        if (!IsServer) return;

        int totalPlayers = NetworkManager.Singleton.ConnectedClientsList.Count;
        
        if (totalPlayers >= 1)
        {
            StartGame();
        }
        
    }
    
    private void StopGame()
    {
        if (!IsServer) return;
        
        PlayerStateDriver[] players = FindObjectsByType<PlayerStateDriver>(FindObjectsSortMode.None);
        foreach (var player in players)
        {
            if (player == null || player.NetworkObject == null) continue;

            if (player.NetworkObject.IsSpawned)
            {
                player.NetworkObject.Despawn(true);
            }
            
            Destroy(player.gameObject);
        }
    }
    
    private void Leaderboard_OnWinnerDeclared()
    {
        StopGame();
    }
    
    private void StartGame()
    {
        OnGameStart?.Invoke();
    }
    
    
    public override void OnNetworkDespawn()
    {
        if (!IsServer) return;
        
        if (NetworkManager.Singleton != null)
            HostSingleton.Instance.GameManager.NetworkServer.OnPlayerSpawned -= OnClientConnected;
        
        Leaderboard.OnWinnerDeclared -= Leaderboard_OnWinnerDeclared;
    }
    
}
