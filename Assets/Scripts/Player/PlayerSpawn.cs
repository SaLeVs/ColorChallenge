using Unity.Netcode;
using UnityEngine;

[DefaultExecutionOrder(100)]
public class PlayerSpawn : NetworkBehaviour
{
    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;

        Vector3 spawnPoint = SpawnPoint.GetRandomSpawnPos();
        transform.position = spawnPoint;

        base.OnNetworkSpawn();
    }
}
