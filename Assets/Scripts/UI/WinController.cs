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
        if (NetworkManager.Singleton == null) return;
        
        HostSingleton.Instance.GameManager.NetworkServer.Dispose();
        ClientSingleton.Instance.GameManager.Dispose();
        
        NetworkManager.Singleton.Shutdown();
        
    }
    
    public void LeaveOnlineGame()
    {
        HostSingleton.Instance.GameManager.NetworkServer.Dispose();
        ClientSingleton.Instance.GameManager.Dispose();
    }
    
}
