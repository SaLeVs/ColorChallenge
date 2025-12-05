using System;
using UnityEngine.AI;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class HealingDrone : NetworkBehaviour
{
    public static event Action<Vector3> OnDroneHealing;
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private Transform[] points;
    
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
    private int _currentIndexPoint;
    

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
        else
        {
            agent.enabled = false;
            return;
        }

        if (points.Length == 0)
            return;
        
        SetNewDestination();
    }

    
    private void HealingDrone_OnHealPowerChanged(int oldHealPower, int newHealPower)
    {
        healPowerBar.fillAmount = (float)newHealPower / maxHealPower;
    }
    
    private void SetNewDestination()
    {
        _currentIndexPoint = Random.Range(0, points.Length);
        agent.SetDestination(points[_currentIndexPoint].position);
    }
    
    private void StopMovement()
    {
        agent.isStopped = true;
    }

    private void ResumeMovement()
    {
        agent.isStopped = false;
    }
    
    
    private void OnTriggerEnter(Collider other)
    {
        if(!IsServer) return;

        if (!other.attachedRigidbody.TryGetComponent<PlayerStateDriver>(out PlayerStateDriver player)) return;
        
        playersInZone.Add(player);
        
        if (playersInZone.Count == 1)
        {
            StopMovement();
        }
        
    }

    private void OnTriggerExit(Collider other)
    {
        if(!IsServer) return;
        
        if (!other.attachedRigidbody.TryGetComponent<PlayerStateDriver>(out PlayerStateDriver player)) return;
        
        playersInZone.Remove(player);
        
        if (playersInZone.Count == 0)
        {
            ResumeMovement();
        }
    }


    private void Update()
    {
        if(!IsServer) return;
        
        if (points.Length == 0) return;

        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            SetNewDestination();
        }
        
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
                
                OnDroneHealing?.Invoke(transform.position);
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
