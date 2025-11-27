using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;

public class NetworkServer : IDisposable
{
    private NetworkManager _networkManager;
    private NetworkObject _playerPrefab;

    public Action<UserData> OnUserJoined;
    public Action<UserData> OnUserLeft;

    public event Action<string> OnClientLeft;

    private Dictionary<ulong, string> clientIdToAuth = new Dictionary<ulong, string>();
    private Dictionary<string, UserData> authIdToUserData = new Dictionary<string, UserData>();
    private Dictionary<string, int> playerIdToColorIndex = new Dictionary<string, int>();

    public NetworkServer(NetworkManager networkManager, NetworkObject playerPrefab)
    {
        _networkManager = networkManager;
        _playerPrefab = playerPrefab;
        networkManager.ConnectionApprovalCallback += NetworkManager_ApprovalCheck;
        networkManager.OnServerStarted += NetworkManager_OnServerStarted;
    }

    public bool OpenConnection(string ip, int port)
    {
        UnityTransport unityTransport = _networkManager.gameObject.GetComponent<UnityTransport>();
        unityTransport.SetConnectionData(ip, (ushort)port);

        return _networkManager.StartServer();
    }

    private void NetworkManager_ApprovalCheck(NetworkManager.ConnectionApprovalRequest request, NetworkManager.ConnectionApprovalResponse response)
    {
        string payLoad = System.Text.Encoding.UTF8.GetString(request.Payload);
        UserData userData = JsonUtility.FromJson<UserData>(payLoad);
        
        clientIdToAuth[request.ClientNetworkId] = userData.userAuthId;
        authIdToUserData[userData.userAuthId] = userData;
        
        if(!playerIdToColorIndex.TryGetValue(userData.userAuthId, out int existingColorIndex))
        {
            existingColorIndex = playerIdToColorIndex.Count;
            playerIdToColorIndex.Add(userData.userAuthId, existingColorIndex);
        }
        userData.colorIndex = existingColorIndex;
        
        OnUserJoined?.Invoke(userData);
        
        response.Approved = true;
        response.CreatePlayerObject = false;
        _ = SpawnPlayerDelayed(request.ClientNetworkId);
    }

     private async Task SpawnPlayerDelayed(ulong clientId)
     {
         await Task.Delay(100);

         var position = SpawnPoint.GetRandomSpawnPos();
         var rotation = Quaternion.identity;

         NetworkObject playerInstance = GameObject.Instantiate(_playerPrefab, position, rotation);
         playerInstance.SpawnAsPlayerObject(clientId);
     }

    private void NetworkManager_OnServerStarted()
    {
        _networkManager.OnClientDisconnectCallback += NetworkManager_OnClientDisconnectCallback; 
        
    }

    private void NetworkManager_OnClientDisconnectCallback(ulong clientId)
    {
        if (clientIdToAuth.TryGetValue(clientId, out string authId))
        {
            clientIdToAuth.Remove(clientId);
            OnUserLeft?.Invoke(authIdToUserData[authId]);
            playerIdToColorIndex.Remove(authId);
            authIdToUserData.Remove(authId);
            OnClientLeft?.Invoke(authId);
        }
    }

     public UserData GetUserDataByClientId(ulong clientId)
     {
        if(clientIdToAuth.TryGetValue(clientId, out string authId))
        {
             if (authIdToUserData.TryGetValue(authId, out UserData userData))
             {
                 return userData;
             }
             return null;
        }
        return null;
     }

    public void Dispose()
    {
        if(_networkManager != null) { return; }

        _networkManager.ConnectionApprovalCallback -= NetworkManager_ApprovalCheck;
        _networkManager.OnClientDisconnectCallback -= NetworkManager_OnClientDisconnectCallback;
        _networkManager.OnServerStarted -= NetworkManager_OnServerStarted;
        
        if(_networkManager.IsListening)
        {
            _networkManager.Shutdown();
        }
    }
}