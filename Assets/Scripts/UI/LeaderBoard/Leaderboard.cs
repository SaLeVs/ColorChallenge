using System;
using Unity.Netcode;
using UnityEngine;

public class Leaderboard : NetworkBehaviour
{
    [SerializeField] private Transform leaderboardEmptyHolder;
    [SerializeField] private LeaderboardEntity leaderboardEntity;
    
    private NetworkList<LeaderboardEntityState> _leaderboardEntities;

    private void Awake()
    {
        _leaderboardEntities = new NetworkList<LeaderboardEntityState>();
    }
}
