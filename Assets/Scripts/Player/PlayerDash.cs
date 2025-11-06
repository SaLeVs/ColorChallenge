using System.Collections;
using Unity.Netcode;
using UnityEngine;

public class PlayerDash : NetworkBehaviour
{
    [SerializeField] private float dashForce;
    [SerializeField] private float dashCooldown;
    [SerializeField] private float dashDuration;

    private bool _isCooldownActive;
    private Coroutine _dashCoroutine;
    private WaitForSeconds _dashCooldownTimer;
    private WaitForFixedUpdate _waitForFixedDeltaTime;
    private float _originalMaxSpeed;
    private Vector3 _dashDirection;

    private PlayerStateData _playerStateData;
    private PlayerContext _playerContext;
    

    public void SetStateData(PlayerStateData playerData) => _playerStateData = playerData;
    public void SetPlayerContext(PlayerContext context) => _playerContext = context;

    public override void OnNetworkSpawn()
    {
        _dashCooldownTimer = new WaitForSeconds(dashCooldown);
        _waitForFixedDeltaTime = new WaitForFixedUpdate();
    }
    
    

    [Rpc(SendTo.Server)]
    public void SendDashRequestServerRpc(bool isDashing)
    {
        if (!isDashing) return;
        if (_isCooldownActive) return;

        _originalMaxSpeed = _playerStateData.velocityController.GetMaxSpeed();
        _dashDirection = _playerContext.orientation.forward * _playerStateData.moveInput.y + _playerContext.orientation.right * _playerStateData.moveInput.x;

        if (_dashDirection.sqrMagnitude < 0.1f)
        {
            _dashDirection = _playerContext.orientation.forward;
        }

        _dashDirection.Normalize();
        

        _isCooldownActive = true;
        _playerStateData.velocityController.SetMaxSpeed(dashForce);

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

            _playerContext.rb.AddForce(dashDirection * dashForce, ForceMode.VelocityChange);
            Debug.Log($"[PlayerDash] Dashing in direction: {dashDirection}, Force: {dashForce}");
            yield return _waitForFixedDeltaTime;
        }
        

        yield return _dashCooldownTimer;
        _isCooldownActive = false;
        _dashCoroutine = null;
    }
}
