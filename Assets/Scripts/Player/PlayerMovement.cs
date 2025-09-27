using Unity.Netcode;
using UnityEngine;

public class PlayerMovement : NetworkBehaviour
{
    
    [SerializeField] private InputReader inputReader;
    [SerializeField] private Rigidbody rb;
    
    [SerializeField] private float movementSpeed;
    
    private Vector2 _movementInput;
    private Vector2 _serverMovementInput;


    public override void OnNetworkSpawn()
    {
        if (!IsOwner) return;

        inputReader.OnMoveEvent += PlayerControls_OnMoveEvent;

    }


    private void PlayerControls_OnMoveEvent(Vector2 movementInput)
    {
        this._movementInput = movementInput.normalized;
        SendInputToServerRpc(this._movementInput);

    }

    [Rpc(SendTo.Server, RequireOwnership = false)]
    private void SendInputToServerRpc(Vector2 movementInput)
    {
        _serverMovementInput = movementInput;

    }

    private void FixedUpdate()
    {
        if (!IsServer) return;

        Vector3 moveDirection = new Vector3(_serverMovementInput.x, 0f, _serverMovementInput.y);
        rb.MovePosition(rb.position + movementSpeed * Time.fixedDeltaTime * moveDirection);

    }


    public override void OnNetworkDespawn()
    {
        if (!IsOwner) return;

        inputReader.OnMoveEvent -= PlayerControls_OnMoveEvent;

    }
}
