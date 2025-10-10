using System.Collections;
using Unity.Netcode;
using UnityEngine;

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
    
    public override void OnNetworkSpawn()
    {
        _dashCooldownTimer = new WaitForSeconds(dashCooldown);
        _dashTimer = new WaitForSeconds(dashDuration);
        _originalMaxSpeed = speedController.GetMaxSpeed();
        
        if (!IsOwner) return;

        inputReader.OnDashEvent += InputReader_OnDashEvent;
        
    }

    private void InputReader_OnDashEvent(bool isDashing)
    {
        if (isDashing)
        {
            SendDashRequestServerRpc();
        }
    }

    [Rpc(SendTo.Server, RequireOwnership = false)]
    private void SendDashRequestServerRpc()
    {
        if (_isCooldownActive) return;

        _isCooldownActive = true;
        speedController.SetMaxSpeed(dashForce);
        Vector3 forceToApply = orientation.forward * dashForce + orientation.up * dashForce;
        rb.AddForce(forceToApply, ForceMode.Impulse);

        if (_dashCoroutine == null)
        {
            _dashCoroutine = StartCoroutine(DashCoroutine());
        }
    }

    private IEnumerator DashCoroutine()
    {
        yield return _dashTimer;
        speedController.SetMaxSpeed(_originalMaxSpeed);
        yield return _dashCooldownTimer;
        _isCooldownActive = false;
        _dashCoroutine = null;
    }
    
    public override void OnNetworkDespawn()
    {
        if (!IsOwner) return;

        inputReader.OnDashEvent -= InputReader_OnDashEvent;
    }
}
