using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public abstract class HealthBarBase : NetworkBehaviour
{
    [SerializeField] protected Health healthComponent;
    
    
    protected virtual void Start()
    {
        healthComponent.currentHealth.OnValueChanged += Health_OnHealthChanged;
        Health_OnHealthChanged(0, healthComponent.currentHealth.Value);
    }

    protected abstract void Health_OnHealthChanged(float previousValue, float newValue);

    protected virtual void OnDestroy()
    
    {
        healthComponent.currentHealth.OnValueChanged -= Health_OnHealthChanged;
    }
}
