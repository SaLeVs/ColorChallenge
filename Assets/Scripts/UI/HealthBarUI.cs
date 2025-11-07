using Sortify;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : NetworkBehaviour
{
    [BetterHeader("References")]
    [SerializeField] private Health health;
    [SerializeField] private Image healthBarImage;
    
    
    public override void OnNetworkSpawn()
    {
        if (!IsClient) return;
        
        health.currentHealth.OnValueChanged += Health_OnHealthChanged;
        Health_OnHealthChanged(0, health.currentHealth.Value);
    }
    
    public override void OnNetworkDespawn()
    {
        if (!IsClient) return;
        
        health.currentHealth.OnValueChanged -= Health_OnHealthChanged;
    }
    
    private void Health_OnHealthChanged(float oldHealth, float newHealth)
    {
        healthBarImage.fillAmount = newHealth / health.MaxHealth;
    }
}
