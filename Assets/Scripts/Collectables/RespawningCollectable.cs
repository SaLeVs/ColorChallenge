using System;
using UnityEngine;

public class RespawningCollectable : Collectable
{
    public event Action<RespawningCollectable> OnCollected;
    private Vector3 _previousPosition;

    private void Update()
    {
        if (_previousPosition != transform.position)
        {
            Show(true);
        }
        
        _previousPosition = transform.position;
    }
    
    public override int Collect()
    {
        if (!IsServer)
        {
            Show(false);
            return 0;
        }

        if (_alreadyCollected) return 0;
        
        _alreadyCollected = true;
        OnCollected?.Invoke(this);
        
        return _collectableValue;
    }

    public void Reset()
    {
        _alreadyCollected = false;
    }
}
