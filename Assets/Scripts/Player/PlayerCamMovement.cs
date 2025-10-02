using System;
using Unity.Cinemachine;
using Unity.Netcode;
using UnityEngine;

public class PlayerCamMovement : NetworkBehaviour
{
    [SerializeField] private InputReader inputReader;
    [SerializeField] private CinemachineVirtualCameraBase _cinemachineCamera;
    
    [SerializeField] private Transform combatLookAt;
    
    [SerializeField] private Transform playerParent;
    [SerializeField] private Transform playerGfx;
    [SerializeField] private Transform playerOrientation;
    
    [SerializeField] private float rotationSpeed;
    [SerializeField] private int ownerCameraPriority = 15;
    
    private Vector2 _camMovementInput;
    private Vector2 _serverCamMovementInput;
    
    
    
    public override void OnNetworkSpawn()
    {
        if (!IsOwner) return;
        
        inputReader.OnMoveEvent += InputReader_OnCamMovementEvent;
        
        _cinemachineCamera.Priority = ownerCameraPriority;
        
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void InputReader_OnCamMovementEvent(Vector2 camMovementInput)
    {
       _camMovementInput = camMovementInput;
       SendInputToServerRpc(_camMovementInput);
    }

    [Rpc(SendTo.Server, RequireOwnership = false)]
    private void SendInputToServerRpc(Vector2 movementInput)
    {
        _serverCamMovementInput = movementInput;
    }

    private void Update()
    {
        if (!IsServer) return;
        
        
        Vector3 viewDir = combatLookAt.position - new Vector3(Camera.main.transform.position.x, combatLookAt.position.y, Camera.main.transform.position.z);
        playerOrientation.forward = viewDir.normalized;
        
        playerGfx.forward = viewDir.normalized;
        
    }

    public override void OnNetworkDespawn()
    {
        if (!IsOwner) return;
        
        inputReader.OnMoveEvent -= InputReader_OnCamMovementEvent;
        _cinemachineCamera = null;
    }
}


