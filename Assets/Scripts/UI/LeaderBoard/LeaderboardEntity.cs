using TMPro;
using Unity.Collections;
using UnityEngine;

public class LeaderboardEntity : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI leaderBoardText;
    
    public ulong ClientId { get; private set; }
    public FixedString32Bytes PlayerName { get; private set; }
    public int Score { get; private set; }
    

    
    public void Initialize(ulong clientId, FixedString32Bytes playerName, int score)
    {
        ClientId = clientId;
        PlayerName = playerName;
        Score = score;

        UpdateScore(Score);
        
    }

    public void UpdateScore(int score)
    {
        Score = score;
        
        UpdateText();
    }
    
    private void UpdateText()
    {
        leaderBoardText.SetText($"1. {PlayerName.ToString()} - {Score}");
    }
}
