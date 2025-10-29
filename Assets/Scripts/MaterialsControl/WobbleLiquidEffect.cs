using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WobbleLiquidEffect : MonoBehaviour
{
    [SerializeField] private Renderer renderer;

    [SerializeField] private float maxWobble;
    [SerializeField] private float wobbleSpeed;
    [SerializeField] private float recovery;
    [SerializeField] private float updateInterval = 0.02f;
    
    private float _updateTimer;
    
    private Vector3 _lastPosition;
    private Vector3 _velocity;
    private Vector3 _lastRotation;  
    private Vector3 _angularVelocity;

    private float _wobbleAmountX;
    private float _wobbleAmountZ;
    private float _wobbleAmountToAddX;
    private float _wobbleAmountToAddZ;
    
    private float _pulse;
    private float _time;
    
    private const string WOBBLE_X = "_WobbleX";
    private const string WOBBLE_Z = "_WobbleZ";
    
    private Material _liquidMaterial;

    private void Awake()
    {
        _liquidMaterial = renderer.material;
    }

    private void Update()
    {
        _updateTimer += Time.deltaTime;
        
        if (_updateTimer < updateInterval)
            return;

        _updateTimer = 0f;
        
        PerformWobbleUpdate();
    }
    
    private void PerformWobbleUpdate()
    {
        _time += Time.deltaTime;

        DecreaseWobbleOverTime();
        SetSineWave();
        SetWobbleInShader();
        WobbleVelocity();
        KeepLastPosition();
    }
    
    private void DecreaseWobbleOverTime()
    {
        _wobbleAmountToAddX = Mathf.Lerp(_wobbleAmountToAddX, 0, Time.deltaTime * (recovery));
        _wobbleAmountToAddZ = Mathf.Lerp(_wobbleAmountToAddZ, 0, Time.deltaTime * (recovery));
    }

    private void SetSineWave()
    {
        _pulse = 2 * Mathf.PI * wobbleSpeed;
        _wobbleAmountX = _wobbleAmountToAddX * Mathf.Sin(_pulse * _time);
        _wobbleAmountZ = _wobbleAmountToAddZ * Mathf.Sin(_pulse * _time);
    }
    
    private void SetWobbleInShader()
    {
        _liquidMaterial.SetFloat(WOBBLE_X, _wobbleAmountX);
        _liquidMaterial.SetFloat(WOBBLE_Z, _wobbleAmountZ);
    }
    
    private void WobbleVelocity()
    {
        _velocity = (_lastPosition - transform.position) / Time.deltaTime;
        _angularVelocity = transform.rotation.eulerAngles - _lastRotation;
        
        _wobbleAmountToAddX += Mathf.Clamp((_velocity.x + (_angularVelocity.z * 0.2f)) * maxWobble, -maxWobble, maxWobble);
        _wobbleAmountToAddZ += Mathf.Clamp((_velocity.z + (_angularVelocity.x * 0.2f)) * maxWobble, -maxWobble, maxWobble);
    }

    private void KeepLastPosition()
    {
        _lastPosition = transform.position;
        _lastRotation = transform.rotation.eulerAngles;
    }

}