using UnityEngine;

[CreateAssetMenu(fileName = "PlayerColorLookUp", menuName = "ScriptableObjects/Player/PlayerColorLookUp")]
public class PlayerColorLookUp : ScriptableObject
{
    [SerializeField] private Color[] playerColors;
    
    public Color GetColorByIndex(int index)
    {
        if (index < 0 || index >= playerColors.Length)
        {
            return Color.white;
        }
        else
        {
            return playerColors[index];
        }
        
    }
}
