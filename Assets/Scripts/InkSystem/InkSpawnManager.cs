using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class InkSpawnManager : NetworkBehaviour
{
    [SerializeField] private GameObject inkPrefab;
    private Dictionary<Vector3, InkColor> _inkPositions;
    
    private static InkSpawnManager _instance;
    
    
    public static InkSpawnManager Instance
    {
        get
        {
            if (_instance != null) { return _instance; }

            _instance = FindAnyObjectByType<InkSpawnManager>();

            if (_instance == null)
            {
                return null;
            }
            return _instance;
        }
    }
    
    private void Awake()
    {
        _inkPositions = new Dictionary<Vector3, InkColor>();
    }
    

    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;
        
        NetworkManager.OnClientConnectedCallback += NetworkManager_OnClientConnectedCallback;
    }

    private void NetworkManager_OnClientConnectedCallback(ulong clientId)
    {
        
    }


    [Rpc(SendTo.Server)]
    public void RequestSpawnInkServerRpc(Vector3 position, InkColor inkColor)
    {
        ObjectPoolManager.SpawnObject(inkPrefab, position, Quaternion.identity, ObjectPoolManager.PoolType.GameObjects);
        _inkPositions.Add(position, inkColor);
        RequestSpawnInkClientRpc(position);
    }
    
    [Rpc(SendTo.ClientsAndHost)]
    private void RequestSpawnInkClientRpc(Vector3 position)
    {
        if (IsServer) return;
        
        ObjectPoolManager.SpawnObject(inkPrefab, position, Quaternion.identity, ObjectPoolManager.PoolType.GameObjects);
    }

    
    public override void OnNetworkDespawn()
    {
        if (!IsServer) return;
        
        NetworkManager.OnClientConnectedCallback -= NetworkManager_OnClientConnectedCallback;
    }
}
