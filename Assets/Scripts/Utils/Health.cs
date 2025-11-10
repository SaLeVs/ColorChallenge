using System;
using Sortify;
using Unity.Netcode;
using UnityEngine;

public class Health : NetworkBehaviour, IDamageable
{
    public Action<Health> OnDie;
    
    [BetterHeader("Settings")] 
    [field: SerializeField] public float MaxHealth {get; private set;}
    
    public NetworkVariable<float> currentHealth = new NetworkVariable<float>();
    private bool _isDead;
    
    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;
        
        currentHealth.Value = MaxHealth;
    }

    public void TakeDamage(float damage)
    {
        ModifyHealth(-damage);
        Debug.Log("Take damage");
    }

    public void RestoreHealth(float heal)
    {
        ModifyHealth(heal);
    }

    private void ModifyHealth(float value)
    {
        if (_isDead) return;
        
        float newHealth = currentHealth.Value + value;
        currentHealth.Value = Mathf.Clamp(newHealth, 0, MaxHealth);
        
        if (currentHealth.Value == 0)
        {
            Debug.Log("Die");
            OnDie?.Invoke(this);
            _isDead = true; 
        }
    }
    
}
