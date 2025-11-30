using System;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class WinController : NetworkBehaviour
{
    [SerializeField] private Button leaveOnlineButton;
    [SerializeField] private Button leaveLanButton;
    
    
    private void OnEnable()
    {
        if (leaveOnlineButton.interactable)
        {
            leaveOnlineButton.gameObject.SetActive(true);
            leaveLanButton.gameObject.SetActive(false);
        }
        else
        {
            leaveLanButton.gameObject.SetActive(true);
            leaveOnlineButton.gameObject.SetActive(false);
        }
        
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
    
    public void LeaveLocalPlayer()
    {
        if(NetworkManager.Singleton.IsHost)
        {
            HostSingleton.Instance.GameManager.Dispose();
        }

        ClientSingleton.Instance.GameManager.Disconnected();
    }
    
    public void LeaveOnlineGame()
    {
        if(NetworkManager.Singleton.IsHost)
        {
            HostSingleton.Instance.GameManager.Dispose();
        }

        ClientSingleton.Instance.GameManager.Disconnected();
    }
    
}
