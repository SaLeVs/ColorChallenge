using System.Threading.Tasks;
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
        Debug.Log("Starting Client...");
    }
    
    public void GoToMenu()
    {
        SceneManager.LoadScene(MenuSceneName, LoadSceneMode.Single);
    }
    
    
}
