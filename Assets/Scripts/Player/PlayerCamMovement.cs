using Unity.Cinemachine;
using Unity.Netcode;
using UnityEngine;

public class PlayerCamMovement : NetworkBehaviour
{
    [SerializeField] private PlayerAimCamera aimCamera;
    [SerializeField] private CinemachineVirtualCameraBase cinemachineCamera;
    [SerializeField] private Transform orientation;
    [SerializeField] private int ownerCameraPriority;
    
    [SerializeField] private GameObject cinemachineCameraTarget;
    [SerializeField] private float topClamp = 70.0f;
    [SerializeField] private float bottomClamp = -30.0f;
    [SerializeField] private bool lockCameraPosition;
    [SerializeField] private float cameraThreshold;
    
    private InputReader inputReader;
    
    private float _sensitivityY = 0.5f;
    private float _sensitivityX = 0.5f;
    
    private float _aimSensitivityY = 0.3f;
    private float _aimSensitivityX = 0.3f;
    
    private float _yaw;
    private float _pitch;
    
    private Vector2 _camMovementInput;
    private bool _isAiming;
    
    private const string _sensibilityKey = "MouseSensibility";
    private const string _aimSensibilityKey = "AimMouseSensibility";
    
    private const float _sensibilityMultiplier = 0.5f;
    
    public override void OnNetworkSpawn()
    {
        if (!IsOwner) return;
        
        inputReader = RebindManager.Instance.GetInputReader();
        
        ResetSensitivity();
        inputReader.OnCamMovementEvent += InputReader_OnCamMovementEvent;
        
        _yaw = cinemachineCameraTarget.transform.rotation.eulerAngles.y;
        cinemachineCamera.Priority = ownerCameraPriority;
        
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        
        OptionsMenu.OnSensibilityChanged += OptionsMenu_OnSensibilityChanged;
        OptionsMenu.OnAimSensibilityChanged += OptionsMenu_OnAimSensibilityChanged;
    }
    
    
    private void ResetSensitivity()
    {
        _sensitivityX = PlayerPrefs.GetFloat(_sensibilityKey, 1f);
        _sensitivityY = PlayerPrefs.GetFloat(_sensibilityKey, 1f);
        
        _aimSensitivityX = PlayerPrefs.GetFloat(_aimSensibilityKey, 1f);
        _aimSensitivityY = PlayerPrefs.GetFloat(_aimSensibilityKey, 1f);
    }
    
    private void OptionsMenu_OnSensibilityChanged(float sensibility)
    {
        _sensitivityX = sensibility;
        _sensitivityY = sensibility;
    }
    
    private void OptionsMenu_OnAimSensibilityChanged(float aimSensibility)
    {
        _aimSensitivityX = aimSensibility;
        _aimSensitivityY = aimSensibility;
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
            if (aimCamera.IsAiming)
            {
                _yaw += _camMovementInput.x * _aimSensitivityX * _sensibilityMultiplier;
                _pitch -= _camMovementInput.y * _aimSensitivityY * _sensibilityMultiplier;
            }
            else
            {
                _yaw += _camMovementInput.x * _sensitivityX * _sensibilityMultiplier;
                _pitch -= _camMovementInput.y * _sensitivityY * _sensibilityMultiplier;
            }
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


