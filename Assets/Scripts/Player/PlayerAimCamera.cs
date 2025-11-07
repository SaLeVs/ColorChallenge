using Unity.Cinemachine;
using Unity.Netcode;
using UnityEngine;

public class PlayerAimCamera : NetworkBehaviour
{
    [SerializeField] private CinemachineVirtualCameraBase cinemachineCamera;
    [SerializeField] private int ownerCameraPriority;
    [SerializeField] private InputReader inputReader;
    [SerializeField] private LayerMask aimColliderMask = new LayerMask();
    [SerializeField] private Transform debugTransform;

    private Vector2 _screenCenterPoint;
    private Ray _aimRay;
    
    public override void OnNetworkSpawn()
    {
        if (!IsOwner) return;
        
        cinemachineCamera.Priority = ownerCameraPriority;
        inputReader.OnAimEvent += InputReader_OnAimEvent;
        _screenCenterPoint = new Vector2(Screen.width / 2f, Screen.height / 2f);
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

    private void Update()
    {
        if (!IsOwner) return;
        
        _aimRay = Camera.main.ScreenPointToRay(_screenCenterPoint);
        
        if (Physics.Raycast(_aimRay, out RaycastHit hit, 1000, aimColliderMask))
        {
            debugTransform.position = hit.point;
        }
    }
    
    public override void OnNetworkDespawn()
    {
        if (!IsOwner) return;
        
        cinemachineCamera.Priority = 0;
        inputReader.OnAimEvent -= InputReader_OnAimEvent;
    }
    
}
