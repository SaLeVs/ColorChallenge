using System;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class WinController : NetworkBehaviour
{
    [SerializeField] private Button leaveOnlineButton;
    [SerializeField] private Button leaveLanButton;

    private bool _cleaned = false;
    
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
    
    private void Start()
    {
        NetworkManager.Singleton.OnClientDisconnectCallback += OnClientDisconnected;
    }
    
    private void OnClientDisconnected(ulong clientId)
    {
        if (_cleaned) return;
        
        bool localLost = NetworkManager.Singleton != null && clientId == NetworkManager.Singleton.LocalClientId;
        if (localLost || (!NetworkManager.Singleton.IsServer && !NetworkManager.Singleton.IsListening))
        {
            CleanAfterServerDrop();
        }
    }
    
    private void CleanAfterServerDrop()
    {
        _cleaned = true;
        
        try
        {
            ClientSingleton.Instance?.GameManager?.Dispose();
        }
        catch (Exception ex)
        {
            Debug.LogException(ex);
        }

        try
        {
            HostSingleton.Instance?.GameManager?.NetworkServer?.Dispose();
        }
        catch (Exception ex)
        {
            Debug.LogException(ex);
        }
        
        try
        {
            if (NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening)
                NetworkManager.Singleton.Shutdown();
        }
        catch (Exception ex)
        {
            Debug.LogException(ex);
        }
        
        leaveOnlineButton?.gameObject?.SetActive(true);
        leaveLanButton?.gameObject?.SetActive(false);
        if (leaveOnlineButton != null) leaveOnlineButton.interactable = true;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
    
    public void LeaveLocalPlayer()
    {
        if (NetworkManager.Singleton == null) return;
        
        HostSingleton.Instance.GameManager.NetworkServer.Dispose();
        ClientSingleton.Instance.GameManager.Dispose();
        
        NetworkManager.Singleton.Shutdown();
        _cleaned = true;
        
    }
    
    public void LeaveOnlineGame()
    {
        HostSingleton.Instance.GameManager.NetworkServer.Dispose();
        ClientSingleton.Instance.GameManager.Dispose();
        _cleaned = true;
    }
    
}
