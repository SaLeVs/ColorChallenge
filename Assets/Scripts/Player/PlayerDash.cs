using System.Collections;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Windows;

public class PlayerDash : NetworkBehaviour
{
    [SerializeField] private Rigidbody rb;
    [SerializeField] private VelocityController velocityController;
    [SerializeField] private Transform orientation;
    
    [SerializeField] private float dashForce;
    [SerializeField] private float dashCooldown;
    [SerializeField] private float dashDuration;
    
    private bool _isCooldownActive;
    private Coroutine _dashCoroutine;
    private WaitForSeconds _dashCooldownTimer;
    private WaitForFixedUpdate _waitForFixedDeltaTime;
    private float _originalMaxSpeed;
    
    private Vector3 _dashDirection;
    
    public override void OnNetworkSpawn()
    {
        _dashCooldownTimer = new WaitForSeconds(dashCooldown);
        _waitForFixedDeltaTime = new WaitForFixedUpdate();;
        _originalMaxSpeed = velocityController.GetMaxSpeed();
    }
    
    
    [Rpc(SendTo.Server, RequireOwnership = false)]
    public void SendDashRequestServerRpc(bool isDashing, Vector2 movementInput)
    {
        if (!isDashing) return;
        if (_isCooldownActive) return;
        
        _dashDirection = orientation.forward * movementInput.y + orientation.right * movementInput.x;

        if (_dashDirection.sqrMagnitude < 0.1f)
        {
            _dashDirection = orientation.forward;
        }
           
        _dashDirection.Normalize();
        
        _isCooldownActive = true;
        velocityController.SetMaxSpeedServer(dashForce);

        if (_dashCoroutine == null)
        {
            _dashCoroutine = StartCoroutine(DashCoroutine(_dashDirection));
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
        
        
        velocityController.SetMaxSpeedServer(_originalMaxSpeed);
        
        yield return _dashCooldownTimer;
        _isCooldownActive = false;
        _dashCoroutine = null;
    }
    
}
