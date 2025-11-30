using System;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NetworkClient : IDisposable
{
    private NetworkManager networkManager;
    private const string MENU_NAME = "Menu";


    public NetworkClient(NetworkManager networkManager)
    {
        this.networkManager = networkManager;

        networkManager.OnClientDisconnectCallback += NetworkManager_OnClientDisconnectCallback;
    }

    private void NetworkManager_OnClientDisconnectCallback(ulong clientId)
    {
        if(clientId != 0 && clientId != networkManager.LocalClientId) { return; }

        Disconnect();
    }

    public void Disconnect()
    {
        if (SceneManager.GetActiveScene().name != MENU_NAME)
        {
            SceneManager.LoadScene(MENU_NAME);
        }

        if (networkManager.IsConnectedClient)
        {
            networkManager.Shutdown();
            Debug.Log("Call shutdown on network manager");
        }
    }

    public void Dispose()
    {
        if(networkManager != null)
        {
            Debug.Log("Dispose was called on NetworkClient");
            networkManager.OnClientDisconnectCallback -= NetworkManager_OnClientDisconnectCallback;
            networkManager = null;
        }
        
    }
}