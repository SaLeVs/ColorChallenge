using TMPro;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class LeaderboardEntity : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI leaderBoardText;
    [SerializeField] private Image backgroundImage;
    
    public ulong ClientId { get; private set; }
    public FixedString32Bytes PlayerName { get; private set; }
    public int Score { get; private set; }
    
    public Color Color { get; private set; }

    
    public void Initialize(ulong clientId, FixedString32Bytes playerName, int score, Color color)
    {
        ClientId = clientId;
        PlayerName = playerName;
        Score = score;
        Color = color;

       /*if (clientId == NetworkManager.Singleton.LocalClientId)
        {
            For Change the UI color for the local player
        } */
       
        UpdateScore(Score);
        ApplyColor();
    }
    
    public void SetColor(Color color)
    {
        Color = color;
        ApplyColor();
    }
    
    private void ApplyColor()
    {
        if (leaderBoardText != null)
            backgroundImage.color = Color;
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
