using System.Text;
using System.Threading.Tasks;
using Unity.Netcode;
using Unity.Services.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ClientGameManager
{
    
    private const string MenuSceneName = "Menu";
    public async Task<bool> InitAsync()
    {
        await UnityServices.InitializeAsync();
        AuthState authState = await AuthenticationWrapper.DoAuth();
        
        if (authState == AuthState.Authenticated)
        {
            Debug.Log("Player authenticated by AuthenticationWrapper.");
            return true;
        }

        return false;
    }
    
    public async Task StartClientAsync()
    {
        UserData userData = new UserData
        {
            userName = PlayerPrefs.GetString(NameSelector.PlayerNameKey, "Missing name")
        };
        
        string payLoad = JsonUtility.ToJson(userData);
        byte[] payLoadBytes = Encoding.UTF8.GetBytes(payLoad);
        
        NetworkManager.Singleton.NetworkConfig.ConnectionData = payLoadBytes;
    }
    
    public void GoToMenu()
    {
        SceneManager.LoadScene(MenuSceneName, LoadSceneMode.Single);
    }
    
    
}
