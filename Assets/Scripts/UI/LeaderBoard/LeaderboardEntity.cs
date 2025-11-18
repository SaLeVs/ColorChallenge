using TMPro;
using Unity.Collections;
using Unity.Netcode;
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

       /*if (clientId == NetworkManager.Singleton.LocalClientId)
        {
            For Change the UI color for the local player
        } */
       
        UpdateScore(Score);
        
    }

    public void UpdateScore(int score)
    {
        Score = score;
        
        UpdateText();
    }
    
    
    public void UpdateText()
    {
        leaderBoardText.SetText($"{transform.GetSiblingIndex() + 1}. {PlayerName.ToString()} - {Score}");
    }
}
