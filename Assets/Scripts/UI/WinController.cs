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
            leaveOnlineButton.gameObject.SetActive(false);
            leaveLanButton.gameObject.SetActive(true);
        }
        else
        {
            leaveLanButton.gameObject.SetActive(false);
            leaveOnlineButton.gameObject.SetActive(true);
        }
        
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
    
    public void LeaveLocalPlayer()
    {
        if (NetworkManager.Singleton == null) return;
        
        NetworkManager.Singleton.Shutdown();
    }
    
}
