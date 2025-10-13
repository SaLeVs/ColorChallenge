using System.Collections;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Windows;

public class PlayerDash : NetworkBehaviour
{
    [SerializeField] private InputReader inputReader;
    [SerializeField] private Rigidbody rb;
    [SerializeField] private Transform orientation;
    [SerializeField] private SpeedController speedController;
    
    [SerializeField] private float dashForce;
    [SerializeField] private float dashCooldown;
    [SerializeField] private float dashDuration;
    
    private bool _isCooldownActive;
    private Coroutine _dashCoroutine;
    private WaitForSeconds _dashCooldownTimer;
    private WaitForSeconds _dashTimer;
    private float _originalMaxSpeed;
    private Vector2 _moveDirection;
    private Vector2 _serverMovementInput;
    
    
    public override void OnNetworkSpawn()
    {
        _dashCooldownTimer = new WaitForSeconds(dashCooldown);
        _dashTimer = new WaitForSeconds(dashDuration);
        _originalMaxSpeed = speedController.GetMaxSpeed();
        
        if (!IsOwner) return;

        inputReader.OnDashEvent += InputReader_OnDashEvent;
        inputReader.OnMoveEvent += InputReader_OnMoveEvent;
        
    }

    private void InputReader_OnMoveEvent(Vector2 context)
    {
        _moveDirection = context.normalized;
        SendInputToServerRpc(_moveDirection);
    }

    private void InputReader_OnDashEvent(bool isDashing)
    {
        if (isDashing)
        {
            SendDashRequestServerRpc(orientation.rotation);
        }
    }
    
    [Rpc(SendTo.Server, RequireOwnership = false)]
    private void SendInputToServerRpc(Vector2 movementInput)
    {
        _serverMovementInput = movementInput;
    }
    
    [Rpc(SendTo.Server, RequireOwnership = false)]
    private void SendDashRequestServerRpc(Quaternion clientOrientation)
    {
        if (_isCooldownActive) return;

        Vector3 dashDirection = orientation.forward * _serverMovementInput.y + orientation.right * _serverMovementInput.x;

        if (dashDirection.sqrMagnitude < 0.1f)
        {
            dashDirection = orientation.forward;
        }
           
        dashDirection.Normalize();

        _isCooldownActive = true;
        speedController.SetMaxSpeedServer(dashForce);

        rb.AddForce(dashDirection * dashForce, ForceMode.Impulse);

        if (_dashCoroutine == null)
        {
            _dashCoroutine = StartCoroutine(DashCoroutine());
        }
    }

    private IEnumerator DashCoroutine()
    {
        yield return _dashTimer;
        speedController.SetMaxSpeedServer(_originalMaxSpeed);
        
        yield return _dashCooldownTimer;
        _isCooldownActive = false;
        _dashCoroutine = null;
    }
    
    public override void OnNetworkDespawn()
    {
        if (!IsOwner) return;

        inputReader.OnDashEvent -= InputReader_OnDashEvent;
        inputReader.OnMoveEvent -= InputReader_OnMoveEvent;
    }
}
