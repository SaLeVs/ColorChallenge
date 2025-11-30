using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class HealingDrone : NetworkBehaviour
{
    [SerializeField] private Image healPowerBar;
    [SerializeField] private int maxHealPower = 50;
    [SerializeField] private float healCooldown = 60f;
    [SerializeField] private float healRate = 1f;
    [SerializeField] private int coinsPerTick = 1;
    [SerializeField] private int healthPerTick = 30;

    private List<PlayerStateDriver> playersInZone = new List<PlayerStateDriver>();


    private void OnTriggerEnter(Collider other)
    {
        if(!IsServer) return;

        if (!other.attachedRigidbody.TryGetComponent<PlayerStateDriver>(out PlayerStateDriver player)) return;
        
        playersInZone.Add(player);
        
        Debug.Log($"Entered: {player.playerName.Value}");
    }

    private void OnTriggerExit(Collider other)
    {
        if(!IsServer) return;
        
        if (!other.attachedRigidbody.TryGetComponent<PlayerStateDriver>(out PlayerStateDriver player)) return;
        
        playersInZone.Remove(player);
        
        Debug.Log($"Left: {player.playerName.Value}");
    }
}
