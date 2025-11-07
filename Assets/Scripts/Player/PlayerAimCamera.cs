using Unity.Cinemachine;
using Unity.Netcode;
using UnityEngine;

public class PlayerAimCamera : NetworkBehaviour
{
    [SerializeField] private CinemachineVirtualCameraBase cinemachineCamera;
    [SerializeField] private int ownerCameraPriority;
    [SerializeField] private InputReader inputReader;
    
    
    public override void OnNetworkSpawn()
    {
        if (!IsOwner) return;
        
        cinemachineCamera.Priority = ownerCameraPriority;
        inputReader.OnAimEvent += InputReader_OnAimEvent;
    }

    private void InputReader_OnAimEvent(bool isAiming)
    {
        if (isAiming)
        {
            cinemachineCamera.gameObject.SetActive(true);
        }
        else
        {
            cinemachineCamera.gameObject.SetActive(false);
        }
        
    }

    
    public override void OnNetworkDespawn()
    {
        if (!IsOwner) return;
        
        cinemachineCamera.Priority = 0;
        inputReader.OnAimEvent -= InputReader_OnAimEvent;
    }
    
}
