using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using Random = UnityEngine.Random;

public class SpawnPoint : MonoBehaviour
{
    private static List<SpawnPoint> spawnPoints = new List<SpawnPoint>();

    private void OnEnable()
    {
        spawnPoints.Add(this);
    }

    public static Vector3 GetRandomSpawnPos()
    {
        Debug.Log($"GetRandomSpawnPos: {spawnPoints.Count} ");
        return spawnPoints.Count == 0 ? Vector3.zero : spawnPoints[Random.Range(0, spawnPoints.Count)].transform.position;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, 1f);
    }

    private void OnDisable()
    {
        spawnPoints.Remove(this);
    }
}
