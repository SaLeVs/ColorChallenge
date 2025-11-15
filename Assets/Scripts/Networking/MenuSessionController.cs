using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuSessionController : MonoBehaviour
{
    private const string GameSceneName = "Game";
    
    public void OnSessionStart()
    {
        SceneManager.LoadScene(GameSceneName);
    }
}
