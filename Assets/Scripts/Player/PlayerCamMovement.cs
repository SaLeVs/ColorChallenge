using Unity.Netcode;
using UnityEngine;

public class PlayerCamMovement : NetworkBehaviour
{
    [SerializeField] private InputReader inputReader;
    [SerializeField] private Transform playerOrientation;

    [SerializeField] private float sensitivityX;
    [SerializeField] private float sensitivityY;

    private float _xRotation;
    private float _yRotation;

    private float _mouseX;
    private float _mouseY;
    
    private Vector2 _camMovementInput;
    private Vector2 _serverCamMovementInput;
    
    public override void OnNetworkSpawn()
    {
        if (!IsOwner) return;
        
        inputReader.OnCamMovementEvent += InputReader_OnCamMovementEvent;
        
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

        _mouseX = _serverCamMovementInput.x * sensitivityX * Time.deltaTime;
        _mouseY = _serverCamMovementInput.y * sensitivityY * Time.deltaTime;
        
        _yRotation += _mouseX;
        _xRotation -= _mouseY;
        
        _xRotation = Mathf.Clamp(_xRotation, -90f, 90f);
        
        transform.rotation = Quaternion.Euler(_xRotation, _yRotation, 0f);
        playerOrientation.rotation = Quaternion.Euler(0f, _yRotation, 0f);
        
        Debug.Log($"MouseX: {_mouseX}, MouseY: {_mouseY}, XRotation: {_xRotation}, YRotation: {_yRotation}");
    }

    public override void OnNetworkDespawn()
    {
        if (!IsOwner) return;
        
        inputReader.OnCamMovementEvent -= InputReader_OnCamMovementEvent;
    }
}


