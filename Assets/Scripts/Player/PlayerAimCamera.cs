using System;
using Unity.Cinemachine;
using Unity.Netcode;
using UnityEngine;

public class PlayerAimCamera : NetworkBehaviour
{
    public static event Action<ulong, Vector3> OnWorldAimOriginChanged;
    
    [SerializeField] private CinemachineVirtualCameraBase cinemachineCamera;
    [SerializeField] private int ownerCameraPriority;
    [SerializeField] private InputReader inputReader;
    [SerializeField] private LayerMask aimColliderMask;
    [SerializeField] private Transform orientation;

    private Vector2 _screenCenterPoint;
    private Ray _aimRay;
    private Vector3 _worldAimOrigin;
    private bool _isAiming;
    
    public override void OnNetworkSpawn()
    {
        if (!IsOwner) return;
        
        cinemachineCamera.Priority = ownerCameraPriority;
        inputReader.OnAimEvent += InputReader_OnAimEvent;
        _screenCenterPoint = new Vector2(Screen.width / 2f, Screen.height / 2f);
    }

    private void InputReader_OnAimEvent(bool isAiming)
    {
        _isAiming = isAiming;
        cinemachineCamera.gameObject.SetActive(isAiming);
    }

    private void Update()
    {
        if (!IsOwner) return;

        CalculateAimRay();
        SetAimDirection(_isAiming);
    }
    
    private void CalculateAimRay()
    {
        _worldAimOrigin = Vector3.zero;
        
        _aimRay = Camera.main.ScreenPointToRay(_screenCenterPoint);
        
        if (Physics.Raycast(_aimRay, out RaycastHit hit, 1000, aimColliderMask))
        {
            _worldAimOrigin = hit.point;
            OnWorldAimOriginChanged?.Invoke(OwnerClientId, _worldAimOrigin);
        }
    }
    
    private void SetAimDirection(bool isAiming)
    {
        if (!isAiming) return;
        
        Vector3 worldAimTarget = _worldAimOrigin;
        worldAimTarget.y = transform.position.y;
        Vector3 aimDirection = (worldAimTarget - transform.position).normalized;
        
        Vector3 currentRotation = orientation.eulerAngles;
        Vector3 newForward = Vector3.Lerp(transform.forward, aimDirection, Time.deltaTime * 20f);
        float yRotation = Quaternion.LookRotation(newForward).eulerAngles.y;
    
        orientation.rotation = Quaternion.Euler(currentRotation.x, yRotation, currentRotation.z);
        
    }
    
    public override void OnNetworkDespawn()
    {
        if (!IsOwner) return;
        
        cinemachineCamera.Priority = 0;
        inputReader.OnAimEvent -= InputReader_OnAimEvent;
    }
    
}
