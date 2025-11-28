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

    private void StartGame()
    {
        OnGameStart?.Invoke();
    }
    
    
    public override void OnNetworkDespawn()
    {
        if (!IsServer) return;
        
        if (NetworkManager.Singleton != null)
            HostSingleton.Instance.GameManager.NetworkServer.OnPlayerSpawned -= OnClientConnected;
    }
    
}
