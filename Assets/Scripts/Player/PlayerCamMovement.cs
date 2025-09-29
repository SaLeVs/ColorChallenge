using System;
using Unity.Cinemachine;
using Unity.Netcode;
using UnityEngine;

public class PlayerCamMovement : NetworkBehaviour
{
    [SerializeField] private InputReader inputReader;
    [SerializeField] private Transform playerParent;
    [SerializeField] private Transform playerGfx;
    [SerializeField] private Transform playerOrientation;
    
    [SerializeField] private float rotationSpeed;
    
    private Vector2 _camMovementInput;
    private Vector2 _serverCamMovementInput;
    
    private CinemachineVirtualCameraBase _cinemachineCamera;
    
    public override void OnNetworkSpawn()
    {
        if (!IsOwner) return;
        
        inputReader.OnMoveEvent += InputReader_OnCamMovementEvent;
        _cinemachineCamera = FindFirstObjectByType<CinemachineVirtualCameraBase>();
        
        if (_cinemachineCamera != null)
        {
            _cinemachineCamera.Follow = playerParent;
            _cinemachineCamera.LookAt = playerParent;
        }
        else
        {
            Debug.LogError("No Cinemachine Virtual Camera found in the scene.");
        }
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

        Vector3 viewDir = playerParent.position - new Vector3(_cinemachineCamera.transform.position.x, playerParent.position.y, _cinemachineCamera.transform.position.z);
        playerOrientation.forward = viewDir.normalized;


        Vector3 inputDir = playerOrientation.forward * _serverCamMovementInput.y + playerOrientation.right * _serverCamMovementInput.x;

        if (inputDir != Vector3.zero)
            playerGfx.forward = Vector3.Slerp(playerGfx.forward, inputDir.normalized, Time.deltaTime * rotationSpeed);
       
    }

    public override void OnNetworkDespawn()
    {
        if (!IsOwner) return;
        
        inputReader.OnMoveEvent -= InputReader_OnCamMovementEvent;
        _cinemachineCamera = null;
    }
}


