using UnityEngine;


public class OnlineMenu : MonoBehaviour
{
    [SerializeField] private GameObject lobbiesListMenu;
    [SerializeField] private GameObject loadingPanel;
    
    public async void CreateSession()
    {
        await HostSingleton.Instance.GameManager.StartHostAsync();
    }

    public async void OnSessionJoin()
    {
        await ClientSingleton.Instance.GameManager.StartClientAsync();
    }
    
    public void ShowLobbiesList()
    {
        lobbiesListMenu.SetActive(true);
    }
    
    public void HideLobbiesList()
    {
        lobbiesListMenu.SetActive(false);
    }
    
    public void ShowLoadingPanel()
    {
        loadingPanel.SetActive(true);
    }
    
    public void HideLoadingPanel()
    {
        loadingPanel.SetActive(false);
    }
}
