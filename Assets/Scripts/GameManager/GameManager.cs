using Unity.Netcode;
using System;
using UnityEngine;

public class GameManager : NetworkBehaviour
{
    public static event Action OnGameStart;

    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;
        
        NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnected;
        
    }

    private void OnClientConnected(ulong clientId)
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
        if (NetworkManager.Singleton != null)
            NetworkManager.Singleton.OnClientConnectedCallback -= OnClientConnected;
        
    }
    
}
