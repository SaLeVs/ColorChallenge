using System;
using TMPro;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;

public class LanMenu : MonoBehaviour
{
    [SerializeField] private TMP_InputField ipInput;
    [SerializeField] private TMP_InputField portInput;
    [SerializeField] private GameObject loadingPanel;
    [SerializeField] private ushort port;
    
    private string _ip;
    private string _port;

    
    public void ValidateIP(string text)
    {
        string filtered = "";

        foreach (char c in text)
        {
            if (char.IsDigit(c))
            {
                filtered += c;
            }
            else if (c == '.')
            {
                filtered += c;
            }
        }
        
        if (filtered != text)
            ipInput.text = filtered;
    }
    
    public void OnChangeIpInputField(string ip)
    {
        _ip = ip;
        Debug.Log($"ip changed to {ip}");
    }

    public void OnChangePortInputField(string portCode)
    {
        _port = portCode;
        Debug.Log($"port changed to {_port}");
    }
    
    public void StartSessionLan()
    {
        UnityTransport transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
        
        transport.SetConnectionData("0.0.0.0", port);
        
        Debug.Log($"Set connection data: port - 0.0.0.0, ip - {_ip}");
        HostSingleton.Instance.GameManager.StartHostAsync();
        NetworkManager.Singleton.StartHost();
        ShowLoadingPanel();
    }
    
    public void JoinSessionLan()
    {
        // if (!ushort.TryParse(_port, out ushort portNumber))
        // {
        //     Debug.LogError("Port number is not valid!");
        //     return;
        // }
        
        UnityTransport transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
        transport.SetConnectionData(_ip, port);
        
        Debug.Log($"Set connection data: port - {port}, ip - {_ip}");
            
        ClientSingleton.Instance.GameManager.StartClientAsync();
        NetworkManager.Singleton.StartClient();
        ShowLoadingPanel();
    }
    
    private void ShowLoadingPanel()
    {
        loadingPanel.SetActive(true);
    }
}
