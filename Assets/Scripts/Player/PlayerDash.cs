using System;
using System.Collections;
using Unity.Netcode;
using UnityEngine;

public class PlayerDash : NetworkBehaviour
{
    
    public event Action<float> OnDashCooldownChanged;
    public static event Action<Vector3> OnDashSound;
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
    
    public void Dash(bool isDashing, Vector2 movementInput)
    {
        if (!isDashing) return;
        if (_isCooldownActive) return;

        _originalMaxSpeed = _playerStateData.velocityController.GetMaxSpeed();
        _dashDirection = _playerContext.orientation.forward * movementInput.y + _playerContext.orientation.right * movementInput.x;
        
        
        if (_dashDirection.sqrMagnitude < 0.1f) _dashDirection = _playerContext.orientation.forward;
        
        _dashDirection.Normalize();
        
        _isCooldownActive = true;
        _playerStateData.velocityController.SetMaxSpeed(dashForce);

        if (_dashCoroutine == null)
            _dashCoroutine = StartCoroutine(ServerDashCoroutine(_dashDirection));
    }

    private IEnumerator ServerDashCoroutine(Vector3 dashDirection)
    {
        float timer = 0f;
        OnDashCooldownChanged?.Invoke(0f);

        while (timer < dashDuration)
        {
            timer += Time.fixedDeltaTime;
            _playerContext.rb.AddForce(dashDirection * dashForce, ForceMode.VelocityChange);
            OnDashSound?.Invoke(transform.position);
            yield return _waitForFixedDeltaTime;
        }

        _playerStateData.velocityController.SetMaxSpeed(_originalMaxSpeed);

        float t = 0f;
        
        while (t < dashCooldown)
        {
            t += Time.deltaTime;
            float normalized = Mathf.Clamp01(t / dashCooldown);
            OnDashCooldownChanged?.Invoke(normalized);
            yield return null;
        }

        OnDashCooldownChanged?.Invoke(1f);

        _isCooldownActive = false;
        _dashCoroutine = null;
    }

    public override void OnNetworkDespawn()
    {
        if (_dashCoroutine != null)
        {
            StopCoroutine(_dashCoroutine);
            _dashCoroutine = null;
        }
    }
}