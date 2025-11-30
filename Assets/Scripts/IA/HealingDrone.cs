using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class HealingDrone : NetworkBehaviour
{
    [SerializeField] private Image healPowerBar;
    
    [SerializeField] private int maxHealPower = 100;
    [SerializeField] private float healCooldown = 10;
    [SerializeField] private float healRate = 1f;
    [SerializeField] private int coinsPerTick = 1;
    [SerializeField] private int healthPerTick = 5;

    private List<PlayerStateDriver> playersInZone = new List<PlayerStateDriver>();
    private NetworkVariable<int> HealPower = new NetworkVariable<int>();

    private float _remainingCooldown;
    private float _tickTimer;
    
    

    public override void OnNetworkSpawn()
    {
        if (IsClient)
        {
            HealPower.OnValueChanged += HealingDrone_OnHealPowerChanged;
            HealingDrone_OnHealPowerChanged(0, HealPower.Value);
        }

        if (IsServer)
        {
            HealPower.Value = maxHealPower;
        }
    }

    
    private void HealingDrone_OnHealPowerChanged(int oldHealPower, int newHealPower)
    {
        healPowerBar.fillAmount = (float)newHealPower / maxHealPower;
    }
    
    private void OnTriggerEnter(Collider other)
    {
        if(!IsServer) return;

        if (!other.attachedRigidbody.TryGetComponent<PlayerStateDriver>(out PlayerStateDriver player)) return;
        
        playersInZone.Add(player);
        
    }

    private void OnTriggerExit(Collider other)
    {
        if(!IsServer) return;
        
        if (!other.attachedRigidbody.TryGetComponent<PlayerStateDriver>(out PlayerStateDriver player)) return;
        
        playersInZone.Remove(player);

    }


    private void Update()
    {
        if(!IsServer) return;

        if (_remainingCooldown > 0f)
        {
            _remainingCooldown -= Time.deltaTime;
            
            if(_remainingCooldown <= 0f)
            {
                HealPower.Value = maxHealPower;
            }
            else
            {
                return;
            }
        }

        _tickTimer += Time.deltaTime;

        if (_tickTimer >= 1 / healRate)
        {
            foreach (PlayerStateDriver player in playersInZone)
            {
                if (HealPower.Value == 0)
                {
                    break;
                }

                if (player.playerHealth.currentHealth.Value == player.playerHealth.MaxHealth)
                {
                    continue;
                }
                
                if(player.collectableWallet.totalCollectables.Value < coinsPerTick) continue;
                
                player.collectableWallet.SpendCoins(coinsPerTick);
                player.playerHealth.RestoreHealth(healthPerTick);
                
                HealPower.Value -= 1;

                if (HealPower.Value == 0)
                {
                    _remainingCooldown = healCooldown;
                }
            }
            
            _tickTimer = _tickTimer % (1 / healRate);
            
        }
    }
    
    public override void OnNetworkDespawn()
    {
        if (IsClient)
        {
            HealPower.OnValueChanged -= HealingDrone_OnHealPowerChanged;
        }
    }
}
