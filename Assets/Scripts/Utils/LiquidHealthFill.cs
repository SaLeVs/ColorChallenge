using Unity.Netcode;
using UnityEngine;

public class LiquidHealthFill : NetworkBehaviour
{
    [SerializeField] private Health health;
    [SerializeField] private Renderer targetRenderer;
    [SerializeField] private string materialPropertyName = "_fillLiquid";
    
    private Material _fillMaterial;
    private float _currentFillValue;
    
    public override void OnNetworkSpawn()
    {
        health.currentHealth.OnValueChanged += Health_OnHealthChanged;
        _fillMaterial = targetRenderer.material;
    }

    private void Health_OnHealthChanged(float previousValue, float newValue)
    {
        _currentFillValue = NormalizeFillValue(newValue);
        Debug.Log($"Current Fill Value: {_currentFillValue}, Normalized: {NormalizeFillValue(newValue)}");
        _fillMaterial.SetFloat(materialPropertyName, _currentFillValue);
    }
    
    private float NormalizeFillValue(float targetFillValue)
    {
        return Mathf.Clamp01(targetFillValue / health.MaxHealth);
    }

    public override void OnNetworkDespawn()
    {
        health.currentHealth.OnValueChanged -= Health_OnHealthChanged;
    }
}
