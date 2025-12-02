using System.Net.NetworkInformation;
using System.Net.Sockets;
using TMPro;
using Unity.Netcode;
using UnityEngine;

public class ShowCodeUI : NetworkBehaviour
{
    [SerializeField] private TextMeshProUGUI codeText;
    [SerializeField] private GameObject codeUi;


    public override void OnNetworkSpawn()
    {
        if(!IsHost) return;
        
        codeUi.SetActive(true);
        string ipv4 = GetEthernetIPv4();
        codeText.SetText(ipv4);
    }

    public string GetEthernetIPv4()
    {
        foreach (NetworkInterface ni in NetworkInterface.GetAllNetworkInterfaces())
        {
            if (ni.NetworkInterfaceType == NetworkInterfaceType.Ethernet &&
                ni.OperationalStatus == OperationalStatus.Up)
            {
                var props = ni.GetIPProperties().UnicastAddresses;

                foreach (var addr in props)
                {
                    if (addr.Address.AddressFamily == AddressFamily.InterNetwork)
                    {
                        return addr.Address.ToString();
                    }
                }
            }
        }

        return "";
    }
}
