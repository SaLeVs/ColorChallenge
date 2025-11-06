using Unity.Cinemachine;
using Unity.Netcode;
using UnityEngine;

public class PlayerAimCamera : NetworkBehaviour
{
    [SerializeField] private CinemachineVirtualCameraBase cinemachineCamera;
    [SerializeField] private int ownerCameraPriority;
    
    public override void OnNetworkSpawn()
    {
        if (!IsOwner) return;
        
        cinemachineCamera.Priority = ownerCameraPriority;
    }
}
