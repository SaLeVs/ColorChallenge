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
    private WaitForFixedUpdate _waitForFixedDeltaTime;
    private float _originalMaxSpeed;
    private Vector2 _moveDirection;
    private Vector2 _serverMovementInput;
    
    
    public override void OnNetworkSpawn()
    {
        _dashCooldownTimer = new WaitForSeconds(dashCooldown);
        _waitForFixedDeltaTime = new WaitForFixedUpdate();;
        _originalMaxSpeed = speedController.GetMaxSpeed();
        
        if (!IsOwner) return;

        inputReader.OnDashEvent += InputReader_OnDashEvent;
        inputReader.OnMoveEvent += InputReader_OnMoveEvent;
    }

    private void InputReader_OnMoveEvent(Vector2 context)
    {
        _moveDirection = context.normalized;
    }

    private void InputReader_OnDashEvent(bool isDashing)
    {
        if (isDashing)
        {
            Vector3 dashDirection = orientation.forward * _moveDirection.y + orientation.right * _moveDirection.x;

            if (dashDirection.sqrMagnitude < 0.1f)
            {
                dashDirection = orientation.forward;
            }
           
            dashDirection.Normalize();
            SendDashRequestServerRpc(dashDirection);
        }
    }
    
    [Rpc(SendTo.Server, RequireOwnership = false)]
    private void SendDashRequestServerRpc(Vector3 dashDirection)
    {
        if (_isCooldownActive) return;

        _isCooldownActive = true;
        speedController.SetMaxSpeedServer(dashForce);

        if (_dashCoroutine == null)
        {
            _dashCoroutine = StartCoroutine(DashCoroutine(dashDirection));
        }
    }

    private IEnumerator DashCoroutine(Vector3 dashDirection)
    {
        float timer = 0f;

        while (timer < dashDuration)
        {
            timer += Time.fixedDeltaTime;
            rb.AddForce(dashDirection * dashForce, ForceMode.VelocityChange);
            yield return _waitForFixedDeltaTime;
        }
        
        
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
