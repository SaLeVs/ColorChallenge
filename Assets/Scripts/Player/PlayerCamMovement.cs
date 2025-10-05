using Unity.Cinemachine;
using Unity.Netcode;
using UnityEngine;

public class PlayerCamMovement : NetworkBehaviour
{
    [SerializeField] private InputReader inputReader;
    [SerializeField] private CinemachineVirtualCameraBase cinemachineCamera;
    [SerializeField] private Transform gfx;
    [SerializeField] private int ownerCameraPriority;
    
    [SerializeField] private GameObject cinemachineCameraTarget;
    [SerializeField] private float sensitivityX = 1.0f;
    [SerializeField] private float sensitivityY = 1.0f;
    [SerializeField] private float topClamp = 70.0f;
    [SerializeField] private float bottomClamp = -30.0f;
    [SerializeField] private float cameraAngleOverride;
    [SerializeField] private bool lockCameraPosition;
    
    private float _yaw;
    private float _pitch;
    private const float Threshold = 0.01f;
    
    private Vector2 _camMovementInput;
    
    
    public override void OnNetworkSpawn()
    {
        if (!IsOwner) return;
        
        
        inputReader.OnCamMovementEvent += InputReader_OnCamMovementEvent;
        _yaw = cinemachineCameraTarget.transform.rotation.eulerAngles.y;
        cinemachineCamera.Priority = ownerCameraPriority;
        
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void InputReader_OnCamMovementEvent(Vector2 camMovementInput)
    {
       _camMovementInput = camMovementInput;
    }

    private void LateUpdate()
    {
        if (!IsOwner) return; 
        
        if (_camMovementInput.sqrMagnitude >= Threshold && !lockCameraPosition)
        {
            _yaw += _camMovementInput.x * sensitivityX * Time.deltaTime;
            _pitch -= _camMovementInput.y * sensitivityY * Time.deltaTime;
        }
        
        _yaw = ClampAngle(_yaw, float.MinValue, float.MaxValue);
        _pitch = ClampAngle(_pitch, bottomClamp, topClamp);
        
        cinemachineCameraTarget.transform.rotation = Quaternion.Euler(_pitch + cameraAngleOverride, _yaw, 0.0f);
        
        gfx.rotation = Quaternion.Euler(0f, _yaw, 0f);
    }
    
    private float ClampAngle(float lfAngle, float lfMin, float lfMax)
    {
        if (lfAngle < -360f) lfAngle += 360f;
        if (lfAngle > 360f) lfAngle -= 360f;
        return Mathf.Clamp(lfAngle, lfMin, lfMax);
    }

    public override void OnNetworkDespawn()
    {
        if (!IsOwner) return;
        
        inputReader.OnCamMovementEvent -= InputReader_OnCamMovementEvent;
        cinemachineCamera = null;
    }
}


