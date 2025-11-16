using System;
using Unity.Netcode;
using UnityEngine;

public class PlayerInkSpawn : NetworkBehaviour
{
    
    [SerializeField] private Transform inkSpawnPoint;
    [SerializeField] private float spawnThreshold = 2f;
    [SerializeField] private InkColor inkColor;
    
    private Vector3 _lastSpawnPos;
    private float _distanceAccumulator = 0f;
    
    public override void OnNetworkSpawn()
    {
        _lastSpawnPos = transform.position;
        _distanceAccumulator = 0f;
    }

    private void Update()
    {
        if (!IsOwner) return;
        
        Vector3 current = transform.position;
        float frameDistance = Vector3.Distance(current, _lastSpawnPos);
        _distanceAccumulator += frameDistance;
        _lastSpawnPos = current;

        if (_distanceAccumulator >= spawnThreshold)
        {
            Vector3 spawnPos = inkSpawnPoint.position;
            InkSpawnManager.Instance.RequestSpawnInkServerRpc(spawnPos, inkColor);
            _distanceAccumulator -= spawnThreshold;
        }
    }
}

public enum InkColor
{
    Red,
    Blue,
    Green,
    Yellow,
    Purple
}
