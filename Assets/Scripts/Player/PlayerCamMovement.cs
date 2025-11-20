using Unity.Cinemachine;
using Unity.Netcode;
using UnityEngine;

public class PlayerCamMovement : NetworkBehaviour
{
    [SerializeField] private InputReader inputReader;
    [SerializeField] private CinemachineVirtualCameraBase cinemachineCamera;
    [SerializeField] private Transform orientation;
    [SerializeField] private int ownerCameraPriority;
    
    [SerializeField] private GameObject cinemachineCameraTarget;
    [SerializeField] private float sensitivityX = 0.5f;
    [SerializeField] private float sensitivityY = 0.5f;
    [SerializeField] private float topClamp = 70.0f;
    [SerializeField] private float bottomClamp = -30.0f;
    [SerializeField] private bool lockCameraPosition;
    [SerializeField] private float cameraThreshold;
    
    private float _yaw;
    private float _pitch;
    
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
        
        if (_camMovementInput.sqrMagnitude >= cameraThreshold && !lockCameraPosition)
        {
            _yaw += _camMovementInput.x * sensitivityX;
            _pitch -= _camMovementInput.y * sensitivityY;
        }
        
        _yaw = ClampAngle(_yaw, float.MinValue, float.MaxValue);
        _pitch = ClampAngle(_pitch, bottomClamp, topClamp);
        
         cinemachineCameraTarget.transform.rotation = Quaternion.Euler(_pitch, _yaw, 0.0f);
        
        orientation.rotation = Quaternion.Euler(0f, _yaw, 0f);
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


