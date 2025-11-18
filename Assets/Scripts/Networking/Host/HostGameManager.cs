using System;
using System.Text;
using System.Threading.Tasks;
using Unity.Netcode;
using Unity.Services.Authentication;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HostGameManager : IDisposable
{
    private const string GameSceneName = "Game";
    public NetworkServer NetworkServer { get; private set; }
    
    public async Task StartHostAsync()
    {
        NetworkServer = new NetworkServer(NetworkManager.Singleton);
        
        UserData userData = new UserData
        {
            userName = PlayerPrefs.GetString(NameSelector.PlayerNameKey, "Missing name"),
            userAuthId = AuthenticationService.Instance.PlayerId
        };
        
        string payLoad = JsonUtility.ToJson(userData);
        byte[] payLoadBytes = Encoding.UTF8.GetBytes(payLoad);
        
        NetworkManager.Singleton.NetworkConfig.ConnectionData = payLoadBytes;
        
        SceneManager.LoadScene(GameSceneName, LoadSceneMode.Single);
    }

    public void Dispose()
    {
        NetworkServer?.Dispose();
    }
}
