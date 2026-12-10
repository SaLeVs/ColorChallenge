using Unity.Netcode;
using UnityEngine;

public class PlayerColorDisplay : NetworkBehaviour
{
    [SerializeField] private PlayerColorLookUp playerColorLookUp;
    [SerializeField] private PlayerStateDriver player;
    
    [SerializeField] private Renderer targetRenderer;
    [SerializeField] private string colorSidePropertyName = "_SideColor";
    [SerializeField] private string colorTopPropertyName = "_TopColor";
    
    private Material _fillMaterial;
    private Color _sideColor;
    private Color _topColor;
    
    public override void OnNetworkSpawn()
    {
        _fillMaterial = targetRenderer.material;
        
        ColorIndex_OnValueChanged(-1, player.colorIndex.Value);
        
        player.colorIndex.OnValueChanged += ColorIndex_OnValueChanged;
    }

    private void ColorIndex_OnValueChanged(int oldColorIndex, int newColorIndex)
    {
        _sideColor = playerColorLookUp.GetColorByIndex(newColorIndex);
        _topColor = playerColorLookUp.GetColorByIndex(newColorIndex);
        
        _fillMaterial.SetColor(colorSidePropertyName, _sideColor);
        _fillMaterial.SetColor(colorTopPropertyName, _topColor);
    }

    public override void OnNetworkDespawn()
    {
        player.colorIndex.OnValueChanged -= ColorIndex_OnValueChanged;
    }
}
