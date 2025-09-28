using System.Collections;
using Unity.Netcode;
using UnityEngine;

public class PlayerDash : NetworkBehaviour
{
    [SerializeField] private InputReader inputReader;
    [SerializeField] private Rigidbody rb;
    [SerializeField] private Transform orientation;
    
    [SerializeField] private float dashForce;
    [SerializeField] private float dashUpwardForce;
    [SerializeField] private float dashDuration;
    [SerializeField] private float dashCooldown;
    
    private bool _isCooldownActive;
    private Coroutine _dashCoroutine;
    private WaitForSeconds _dashCooldownTimer;
    
    public override void OnNetworkSpawn()
    {
        _dashCooldownTimer = new WaitForSeconds(dashCooldown);
        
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
        Vector3 forceToApply = orientation.forward * dashForce + orientation.up * dashUpwardForce;
        rb.AddForce(forceToApply, ForceMode.Impulse);

        if (_dashCoroutine == null)
        {
            _dashCoroutine = StartCoroutine(DashCoroutine());
        }
    }

    private IEnumerator DashCoroutine()
    {
        yield return _dashCooldownTimer;
        _isCooldownActive = false;
    }
    
    public override void OnNetworkDespawn()
    {
        if (!IsOwner) return;

        inputReader.OnDashEvent -= InputReader_OnDashEvent;
    }
}
