using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using Random = UnityEngine.Random;

public class SpawnPoint : MonoBehaviour
{
    private static List<SpawnPoint> spawnPoints = new List<SpawnPoint>();

    private void Awake()
    {
        spawnPoints.Add(this);
    }

    public static Vector3 GetRandomSpawnPos()
    {
        if (spawnPoints.Count == 0)
        {
            var spawnPointsFound = FindObjectsByType<SpawnPoint>(FindObjectsSortMode.None);
            if (spawnPointsFound != null && spawnPointsFound.Length > 0)
            {
                spawnPoints = new List<SpawnPoint>(spawnPointsFound);
            }
        }
        
        return spawnPoints.Count == 0 ? Vector3.zero : spawnPoints[Random.Range(0, spawnPoints.Count)].transform.position;
    }
    
    #if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, 1f);
        }
    #endif
    

    private void OnDestroy()
    {
        spawnPoints.Remove(this);
    }
}
