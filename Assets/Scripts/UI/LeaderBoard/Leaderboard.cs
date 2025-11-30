using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.Netcode;
using UnityEngine;

public class Leaderboard : NetworkBehaviour
{
    public static event Action OnWinnerDeclared;
    
    [SerializeField] private Transform leaderboardEmptyHolder;
    [SerializeField] private LeaderboardEntity leaderboardEntity;
    [SerializeField] private int entitiesToDisplay = 9;
    [SerializeField] private int victoryScore = 50;
    
    [SerializeField] private GameObject victoryScreen;
    [SerializeField] private TextMeshProUGUI winnerText;
    
    [SerializeField] private PlayerColorLookUp playerColorLookUp;
    
    private bool _victoryDeclared;
    private const string TextAnimator = "<incr>";
    
    private NetworkList<LeaderboardEntityState> _leaderboardEntities;
    private List<LeaderboardEntity> _entityDisplays = new List<LeaderboardEntity>();
    
    private void Awake()
    {
        _leaderboardEntities = new NetworkList<LeaderboardEntityState>();
    }

    public override void OnNetworkSpawn()
    {
        if (IsClient)
        {
            _leaderboardEntities.OnListChanged += LeaderBoard_OnLeaderboardEntitiesChanged;
            
            foreach (LeaderboardEntityState entity in _leaderboardEntities)
            {
                LeaderBoard_OnLeaderboardEntitiesChanged(new NetworkListEvent<LeaderboardEntityState>
                {
                    Type = NetworkListEvent<LeaderboardEntityState>.EventType.Add,
                    Value = entity
                });
            }
        }

        if (!IsServer) return;
        
        PlayerStateDriver[] players = FindObjectsByType<PlayerStateDriver>(FindObjectsSortMode.None);
            
        foreach (PlayerStateDriver playerStateDriver in players)
        {
            PlayerStateDriver_OnPlayerSpawned(playerStateDriver);
        }
            
        PlayerStateDriver.OnPlayerSpawned += PlayerStateDriver_OnPlayerSpawned; 
        PlayerStateDriver.OnPlayerDespawned += PlayerStateDriver_OnPlayerDespawned;
    }

    
    private void LeaderBoard_OnLeaderboardEntitiesChanged(NetworkListEvent<LeaderboardEntityState> changeEvent)
    {
        switch (changeEvent.Type)
        {
            case NetworkListEvent<LeaderboardEntityState>.EventType.Add:
                if (!_entityDisplays.Any(x => x.ClientId == changeEvent.Value.ClientId))
                {
                    LeaderboardEntity newEntity = Instantiate(leaderboardEntity, leaderboardEmptyHolder);
                    Color color = playerColorLookUp != null ? playerColorLookUp.GetColorByIndex(changeEvent.Value.ColorIndex) : Color.white;
                    newEntity.Initialize(changeEvent.Value.ClientId, changeEvent.Value.PlayerName, changeEvent.Value.Score, color);
                    _entityDisplays.Add(newEntity);
                }
                break;
            case NetworkListEvent<LeaderboardEntityState>.EventType.Remove:
                LeaderboardEntity displayToRemove = _entityDisplays.FirstOrDefault(x => x.ClientId == changeEvent.Value.ClientId);
                if (displayToRemove != null)
                {
                    displayToRemove.transform.SetParent(null);
                    Destroy(displayToRemove.gameObject);
                    _entityDisplays.Remove(displayToRemove);
                }
                break;
            case NetworkListEvent<LeaderboardEntityState>.EventType.Value:
                LeaderboardEntity displayToUpdate = _entityDisplays.FirstOrDefault(x => x.ClientId == changeEvent.Value.ClientId);
                if (displayToUpdate != null)
                {
                    displayToUpdate.UpdateScore(changeEvent.Value.Score);
                    
                    if (playerColorLookUp != null)
                    {
                        var newColor = playerColorLookUp.GetColorByIndex(changeEvent.Value.ColorIndex);
                        displayToUpdate.SetColor(newColor);
                    }
                }
                break;
                
        }
        
        _entityDisplays.Sort((x, y) => y.Score.CompareTo(x.Score));

        for (int i = 0; i < _entityDisplays.Count; i++)
        {
            _entityDisplays[i].transform.SetSiblingIndex(i);
            _entityDisplays[i].UpdateText();
            _entityDisplays[i].gameObject.SetActive(i <= entitiesToDisplay - 1);
        }
        
        LeaderboardEntity myDisplay = _entityDisplays.FirstOrDefault(x => x.ClientId == NetworkManager.Singleton.LocalClientId);
        
        if (myDisplay != null)
        {
            if (myDisplay.transform.GetSiblingIndex() >= entitiesToDisplay)
            {
                leaderboardEmptyHolder.GetChild(entitiesToDisplay -1).gameObject.SetActive(false);
                myDisplay.gameObject.SetActive(true);
            }
            
        }
        
    }
    
    private void PlayerStateDriver_OnPlayerSpawned(PlayerStateDriver player)
    {
        _leaderboardEntities.Add(new LeaderboardEntityState
        {
            ClientId = player.OwnerClientId,
            PlayerName = player.playerName.Value,
            Score = 0,
            ColorIndex = player.colorIndex.Value
        });
        
        player.collectableWallet.totalCollectables.OnValueChanged += (oldCoins, newCoins) => 
            PlayerCollectableWallet_OnValueChanged(player.OwnerClientId, newCoins);
    }

    private void PlayerCollectableWallet_OnValueChanged(ulong clientId, int newValue)
    {
        for (int i = 0; i < _leaderboardEntities.Count; i++)
        {
            if (_leaderboardEntities[i].ClientId != clientId) continue;
            
            _leaderboardEntities[i] = new LeaderboardEntityState()
            {
                ClientId = _leaderboardEntities[i].ClientId,
                PlayerName = _leaderboardEntities[i].PlayerName,
                Score = newValue,
                ColorIndex = _leaderboardEntities[i].ColorIndex
            };
            
            if (_leaderboardEntities[i].Score >= victoryScore)
            {
                DeclareVictoryClientRpc(clientId);
            }
            
            return;
        }

        
    }

    private void PlayerStateDriver_OnPlayerDespawned(PlayerStateDriver player)
    {
        if (_leaderboardEntities == null) return;
        
        foreach (LeaderboardEntityState entity in _leaderboardEntities)
        {
            if (entity.ClientId != player.OwnerClientId) continue;

            _leaderboardEntities.Remove(entity);
            break;    
        }
        
        player.collectableWallet.totalCollectables.OnValueChanged -= (oldCoins, newCoins) => 
            PlayerCollectableWallet_OnValueChanged(player.OwnerClientId, newCoins);
    }
    
    [Rpc(SendTo.ClientsAndHost)]
    private void DeclareVictoryClientRpc(ulong clientId)
    {
        if (_victoryDeclared) return;
        
        _victoryDeclared = true;
        
        
        if (_leaderboardEntities == null || _leaderboardEntities.Count == 0) return;

        foreach (var entry in _leaderboardEntities)
        {
            if (entry.ClientId != clientId) continue;
            
            ShowVictoryScreenClientRpc(entry.PlayerName.ToString());
            return;
        }
    }
    
    [Rpc(SendTo.ClientsAndHost)]
    private void ShowVictoryScreenClientRpc(string winnerName)
    {
        OnWinnerDeclared?.Invoke();
        victoryScreen.SetActive(true);
        winnerText.SetText($"{TextAnimator} {winnerName} wins with {victoryScore} points! {TextAnimator}");
    }
    
    public override void OnNetworkDespawn()
    {
        if (IsClient)
        {
            _leaderboardEntities.OnListChanged -= LeaderBoard_OnLeaderboardEntitiesChanged;
        }
        
        PlayerStateDriver.OnPlayerSpawned -= PlayerStateDriver_OnPlayerSpawned; 
        PlayerStateDriver.OnPlayerDespawned -= PlayerStateDriver_OnPlayerDespawned;
    }

    public override void OnDestroy()
    {
        _leaderboardEntities.OnListChanged -= LeaderBoard_OnLeaderboardEntitiesChanged;
        PlayerStateDriver.OnPlayerSpawned -= PlayerStateDriver_OnPlayerSpawned; 
        PlayerStateDriver.OnPlayerDespawned -= PlayerStateDriver_OnPlayerDespawned;
    }
}
