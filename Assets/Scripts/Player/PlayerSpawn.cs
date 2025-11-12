using Unity.Netcode;
using UnityEngine;

[DefaultExecutionOrder(0)]
public class PlayerSpawn : NetworkBehaviour
{
    public override void OnNetworkSpawn()
    {
        if (!IsServer)
        {
            enabled = false;
            return;
        }
        
        SpawnPlayer();
        base.OnNetworkSpawn();
    }

    private void SpawnPlayer()
    {
        Vector3 spawnPoint = SpawnPoint.GetRandomSpawnPos();
        transform.position = spawnPoint;
    }
}
