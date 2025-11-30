using System;using System.Text;
using System.Threading.Tasks;
using Unity.Multiplayer.Widgets;
using Unity.Netcode;
using Unity.Services.Authentication;
using Unity.Services.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ClientGameManager : IDisposable
{
    private NetworkClient _networkClient;
    private const string MenuSceneName = "Menu";
    
    
    public async Task<bool> InitAsync()
    {
        await UnityServices.InitializeAsync();

        _networkClient = new NetworkClient(NetworkManager.Singleton);
        
        AuthState authState = await AuthenticationWrapper.DoAuth();
        
        if (authState == AuthState.Authenticated)
        {
            WidgetServiceInitialization.ServicesInitialized();
            return true;
        }

        return false;
    }
    
    public Task StartClientAsync()
    {
        UserData userData = new UserData
        {
            userName = PlayerPrefs.GetString(NameSelector.PlayerNameKey, "Missing name"),
            userAuthId = AuthenticationService.Instance.PlayerId
        };
        
        string payLoad = JsonUtility.ToJson(userData);
        byte[] payLoadBytes = Encoding.UTF8.GetBytes(payLoad);
        
        NetworkManager.Singleton.NetworkConfig.ConnectionData = payLoadBytes;
        return Task.CompletedTask;
    }
    
    public void GoToMenu()
    {
        SceneManager.LoadScene(MenuSceneName, LoadSceneMode.Single);
    }


    public void Disconnected()
    {
        Debug.Log("Disconnected");
        _networkClient.Disconnect();
        Dispose();
    }
    
    public void Dispose()
    {
        _networkClient?.Dispose();
    }
}
