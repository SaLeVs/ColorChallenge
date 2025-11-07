using System;
using Sortify;
using Unity.Netcode;
using UnityEngine;

public class FollowTransform : NetworkBehaviour
{
    [BetterHeader("References")]
    [SerializeField] private Transform target;
    
    [BetterHeader("Settings")]
    [SerializeField] private bool followPosition;
    [SerializeField] private bool followRotation;
    [SerializeField] private bool followScale;
    
    [Space(5)]
    [SerializeField] private bool useInterpolation;
    [SerializeField] private float interpolationSpeed;
    
    
    
    
    private void LateUpdate()
    {
        
        if (target == null) return;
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
            transform.position = Vector3.Lerp(transform.position, target.position, interpolationSpeed * Time.deltaTime);

        if (followRotation)
            transform.rotation = Quaternion.Lerp(transform.rotation, target.rotation, interpolationSpeed * Time.deltaTime);

        if (followScale)
            transform.localScale = Vector3.Lerp(transform.localScale, target.localScale, interpolationSpeed * Time.deltaTime);
    }

    private void Move()
    {
        if (followPosition)
            transform.position = target.position;

        if (followRotation)
            transform.rotation = target.rotation;

        if (followScale)
            transform.localScale = target.localScale;
    }

    public void SetTarget(Transform target)
    {
        this.target = target;
    }

    private void OnDisable()
    {
        target = null; 
    }
}
