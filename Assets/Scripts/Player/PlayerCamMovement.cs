using System;
using Unity.Cinemachine;
using Unity.Netcode;
using UnityEngine;

public class PlayerCamMovement : NetworkBehaviour
{
    [SerializeField] private InputReader inputReader;
    [SerializeField] private CinemachineVirtualCameraBase _cinemachineCamera;
    
    [SerializeField] private Transform playerGfx;
    [SerializeField] private Transform playerOrientation;
    [SerializeField] private Transform cameraPivot;
    
    [SerializeField] private float rotationSpeed;
    [SerializeField] private int ownerCameraPriority = 15;

    [SerializeField] private float sensitivity = 1.5f;
    [SerializeField] private float pitchMin = -40f;
    [SerializeField] private float pitchMax = 80f;

    private float yaw;
    private float pitch;
    
    private Vector2 _camMovementInput;
    
    
    public override void OnNetworkSpawn()
    {
        if (!IsOwner) return;
        
        inputReader.OnCamMovementEvent += InputReader_OnCamMovementEvent;
        
        _cinemachineCamera.Priority = ownerCameraPriority;
        
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void InputReader_OnCamMovementEvent(Vector2 camMovementInput)
    {
       _camMovementInput = camMovementInput;
    }

    private void Update()
    {
        if (!IsOwner) return; 
        
        yaw += _camMovementInput.x * sensitivity * rotationSpeed * Time.deltaTime;
        pitch -= _camMovementInput.y * sensitivity * rotationSpeed * Time.deltaTime;

        pitch = Mathf.Clamp(pitch, pitchMin, pitchMax);
        
        playerOrientation.rotation = Quaternion.Euler(0f, yaw, 0f);
        
        cameraPivot.rotation = Quaternion.Euler(pitch, yaw, 0f);
        
        playerGfx.forward = playerOrientation.forward;
        
    }

    public override void OnNetworkDespawn()
    {
        if (!IsOwner) return;
        
        inputReader.OnCamMovementEvent -= InputReader_OnCamMovementEvent;
        _cinemachineCamera = null;
    }
}


