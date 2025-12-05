using System;
using System.Collections;
using Unity.Multiplayer.Widgets;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class WinController : NetworkBehaviour
{
    public static event Action OnWinSound;
    
    [SerializeField] private Button leaveOnlineButton;
    [SerializeField] private Button leaveLanButton;
    
    
    private void OnEnable()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        SetButtonsForLeave();
        OnWinSound?.Invoke();
    }

    private void SetButtonsForLeave()
    {
        if(MultiplayerMode.IsOnline)
        {
            leaveOnlineButton.gameObject.SetActive(true);
            leaveLanButton.gameObject.SetActive(false);
        }
        else
        {
            leaveOnlineButton.gameObject.SetActive(false);
            leaveLanButton.gameObject.SetActive(true);
        }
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
