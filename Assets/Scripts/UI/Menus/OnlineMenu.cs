using UnityEngine;

public class OnlineMenu : MonoBehaviour
{
    public async void CreateSession()
    {
        await HostSingleton.Instance.GameManager.StartHostAsync();
    }

    public async void OnSessionJoin()
    {
        await ClientSingleton.Instance.GameManager.StartClientAsync();
    }
}
