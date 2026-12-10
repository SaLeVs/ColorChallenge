using System;
using Unity.Cinemachine;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class PlayerAimCamera : NetworkBehaviour
{
    public static event Action<Vector3> OnPlayerAimSound;
    public static event Action<ulong, Vector3> OnWorldAimOriginChanged;
    
    [SerializeField] private CinemachineVirtualCameraBase cinemachineCamera;
    [SerializeField] private int ownerCameraPriority;
    
    [SerializeField] private LayerMask aimColliderMask;
    [SerializeField] private Transform orientation;
    [SerializeField] private Image croshairImage;
    
    public bool IsAiming => _isAiming;
    
    private Camera _mainCamera;
    private Vector2 _screenCenterPoint;
    private Ray _aimRay;
    private Vector3 _worldAimOrigin;
    private bool _isAiming;
    private bool _wasAiming;
    
    private InputReader inputReader;
    public override void OnNetworkSpawn()
    {
        if (!IsOwner) return;
        
        cinemachineCamera.Priority = ownerCameraPriority;
        inputReader = RebindManager.Instance.GetInputReader();
        inputReader.OnAimEvent += InputReader_OnAimEvent;
        _screenCenterPoint = new Vector2(Screen.width / 2f, Screen.height / 2f);
    }

    private void InputReader_OnAimEvent(bool isAiming)
    {
        if (!_wasAiming && isAiming)
        {
            OnPlayerAimSound?.Invoke(transform.position);
        }
        
        _isAiming = isAiming;
        _wasAiming = isAiming;
        
        cinemachineCamera.gameObject.SetActive(isAiming);
        croshairImage.enabled = isAiming;
    }

    private void Update()
    {
        if (!IsOwner) return;
        
        CalculateAimRay();
        SetAimDirection(_isAiming);
    }
    
    private void CalculateAimRay()
    {
        // Recompute every frame so the crosshair stays centered if the window is resized.
        _screenCenterPoint = new Vector2(Screen.width / 2f, Screen.height / 2f);
        _aimRay = Camera.main.ScreenPointToRay(_screenCenterPoint);

        // Aiming at the sky (nothing hit) used to leave the previous direction, so shots went the wrong way.
        _worldAimOrigin = Physics.Raycast(_aimRay, out RaycastHit hit, 1000, aimColliderMask)
            ? hit.point
            : _aimRay.GetPoint(1000);

        // Weapons only fire while aiming, so only then send the aim to the server (was an RPC every frame).
        if (_isAiming)
            OnWorldAimOriginChanged?.Invoke(OwnerClientId, _worldAimOrigin);
    }
    
    private void SetAimDirection(bool isAiming)
    {
        if (!isAiming) return;
        
        Vector3 worldAimTarget = _worldAimOrigin;
        worldAimTarget.y = transform.position.y;
        Vector3 aimDirection = (worldAimTarget - transform.position);
        aimDirection.y = 0f;

        if (aimDirection.sqrMagnitude < 0.0001f) return;

        aimDirection.Normalize();
        
        float targetY = Quaternion.LookRotation(aimDirection).eulerAngles.y;
        Vector3 currentEuler = orientation.eulerAngles;
        Quaternion targetRotation = Quaternion.Euler(currentEuler.x, targetY, currentEuler.z);
        
        orientation.rotation = Quaternion.Slerp(orientation.rotation, targetRotation, Time.deltaTime * 20f);
    }
    
    public override void OnNetworkDespawn()
    {
        if (!IsOwner) return;
        
        cinemachineCamera.Priority = 0;
        inputReader.OnAimEvent -= InputReader_OnAimEvent;
    }
    
}
