using Unity.Netcode;
using UnityEngine;

[DefaultExecutionOrder(100)]
public class PlayerSpawn : NetworkBehaviour
{
    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            Vector3 spawnPoint = SpawnPoint.GetRandomSpawnPos();
            transform.position = spawnPoint;
        }
        else
        {
            enabled = false;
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
