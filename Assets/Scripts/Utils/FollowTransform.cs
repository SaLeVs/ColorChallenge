using System;
using Sortify;
using Unity.Netcode;
using UnityEngine;

public class FollowTransform : NetworkBehaviour
{
    [BetterHeader("Settings")]
    [SerializeField] private bool followPosition;
    [SerializeField] private bool followRotation;
    [SerializeField] private bool followScale;
    
    [Space(5)]
    [SerializeField] private bool useInterpolation;
    [SerializeField] private float interpolationSpeed;
    
    private Transform _target;
    
    
    private void LateUpdate()
    {
        
        if (_target == null) return;
        if (!IsClient) return;
        
        if (useInterpolation)
        {
            MoveWithInterpolation();
        }
        else
        {
            Move();
        }
    }

    private void MoveWithInterpolation()
    {
        if (followPosition)
            transform.position = Vector3.Lerp(transform.position, _target.position, interpolationSpeed * Time.deltaTime);

        if (followRotation)
            transform.rotation = Quaternion.Lerp(transform.rotation, _target.rotation, interpolationSpeed * Time.deltaTime);

        if (followScale)
            transform.localScale = Vector3.Lerp(transform.localScale, _target.localScale, interpolationSpeed * Time.deltaTime);
    }

    private void Move()
    {
        if (followPosition)
            transform.position = _target.position;

        if (followRotation)
            transform.rotation = _target.rotation;

        if (followScale)
            transform.localScale = _target.localScale;
    }

    public void SetTarget(Transform target)
    {
        _target = target;
    }

    private void OnDisable()
    {
        _target = null; 
    }
}
