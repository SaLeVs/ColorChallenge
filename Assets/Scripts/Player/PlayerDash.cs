using System.Collections;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Windows;

public class PlayerDash : NetworkBehaviour
{
    [SerializeField] private Rigidbody rb;
    [SerializeField] private SpeedController speedController;
    
    [SerializeField] private float dashForce;
    [SerializeField] private float dashCooldown;
    [SerializeField] private float dashDuration;
    
    private bool _isCooldownActive;
    private Coroutine _dashCoroutine;
    private WaitForSeconds _dashCooldownTimer;
    private WaitForFixedUpdate _waitForFixedDeltaTime;
    private float _originalMaxSpeed;
    
    
    public override void OnNetworkSpawn()
    {
        _dashCooldownTimer = new WaitForSeconds(dashCooldown);
        _waitForFixedDeltaTime = new WaitForFixedUpdate();;
        _originalMaxSpeed = speedController.GetMaxSpeed();
    }
    
    
    [Rpc(SendTo.Server, RequireOwnership = false)]
    public void SendDashRequestServerRpc(Vector3 dashDirection)
    {
        if (_isCooldownActive) return;

        _isCooldownActive = true;
        speedController.SetMaxSpeedServer(dashForce);

        if (_dashCoroutine == null)
        {
            _dashCoroutine = StartCoroutine(DashCoroutine(dashDirection));
            Debug.Log($"Dash started in direction: {dashDirection}");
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
    
}
