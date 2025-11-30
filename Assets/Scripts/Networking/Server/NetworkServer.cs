using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NetworkServer : IDisposable
{
    private NetworkManager _networkManager;
    private NetworkObject _playerPrefab;

    public Action<UserData> OnUserJoined;
    public Action<UserData> OnUserLeft;
    
    public Action OnPlayerSpawned;
    public event Action<string> OnClientLeft;

    private Dictionary<ulong, string> clientIdToAuth = new Dictionary<ulong, string>();
    private Dictionary<string, UserData> authIdToUserData = new Dictionary<string, UserData>();
    private Dictionary<string, int> playerIdToColorIndex = new Dictionary<string, int>();

    private const string GameSceneName = "Game";
    
    public NetworkServer(NetworkManager networkManager, NetworkObject playerPrefab)
    {
        if (NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.ConnectionApprovalCallback = null;
            NetworkManager.Singleton.OnClientDisconnectCallback -= NetworkManager_OnClientDisconnectCallback;
        }
        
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
        
        response.CreatePlayerObject = false;
        response.Approved = true;
    }

     private async Task SpawnPlayerDelayed(ulong clientId)
     {
         await Task.Delay(100);

         Vector3 position = SpawnPoint.GetRandomSpawnPos();

         NetworkObject playerInstance = GameObject.Instantiate(_playerPrefab, position, Quaternion.identity);
         playerInstance.SpawnAsPlayerObject(clientId);
         Debug.Log($"Player spawned at {position}");
     }

    private void NetworkManager_OnServerStarted()
    {
        _networkManager.OnClientDisconnectCallback += NetworkManager_OnClientDisconnectCallback;
        
        _networkManager.SceneManager.VerifySceneBeforeLoading = VerifySceneBeforeLoading;
        _networkManager.SceneManager.SetClientSynchronizationMode(LoadSceneMode.Single);
        
        _networkManager.SceneManager.OnLoadComplete += SceneManager_OnLoadComplete;
        
        _networkManager.SceneManager.LoadScene(GameSceneName, LoadSceneMode.Single);
    }

    private void SceneManager_OnLoadComplete(ulong clientId, string sceneName, LoadSceneMode loadSceneMode)
    {
        if (sceneName != "Game") return;
        
        OnPlayerSpawned?.Invoke();
        _ = SpawnPlayerDelayed(clientId);
        Debug.Log("Scene manager reported load complete for Game scene");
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
     
     private bool VerifySceneBeforeLoading(int sceneIndex, string sceneName, LoadSceneMode loadSceneMode)
     {
         if (loadSceneMode == LoadSceneMode.Additive)
             return false;

         return true;
     }

    public void Dispose()
    {
        Debug.Log("network manager was null");
        
        if(_networkManager == null) { return; }

        Debug.Log("Dispose was called on NetworkServer");
        
        _networkManager.ConnectionApprovalCallback -= NetworkManager_ApprovalCheck;
        _networkManager.OnClientDisconnectCallback -= NetworkManager_OnClientDisconnectCallback;
        _networkManager.OnServerStarted -= NetworkManager_OnServerStarted;
        
        if(_networkManager.SceneManager != null)
            _networkManager.SceneManager.OnLoadComplete -= SceneManager_OnLoadComplete;
        
        if(_networkManager.IsListening)
        {
            _networkManager.Shutdown();
        }
        
        _networkManager = null;
    }
}