using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HostGameManager
{
    private const string GameSceneName = "Game";
  
    public async Task StartHostAsync()
    {
        SceneManager.LoadScene(GameSceneName, LoadSceneMode.Single);
    }
}
