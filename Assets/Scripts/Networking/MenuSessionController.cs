using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuSessionController : MonoBehaviour
{
    public async void OnSessionStart()
    {
        await HostSingleton.Instance.GameManager.StartHostAsync();
    }
}
