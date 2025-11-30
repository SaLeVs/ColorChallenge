using Unity.Netcode;
using UnityEngine;
using UnityEngine.AI;

public class MovingDrone : NetworkBehaviour
{
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private Transform[] points;
    
    private int _currentIndexPoint;
    
    public override void OnNetworkSpawn()
    {
        if (!IsServer)
        {
            agent.enabled = false;
            return;
        }

        if (points.Length == 0)
            return;
        
        SetNewDestination();
    }
    
    private void Update()
    {
        if (!IsServer) return;
        if (points.Length == 0) return;

        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            SetNewDestination();
        }
    }

    
    private void SetNewDestination()
    {
        _currentIndexPoint = Random.Range(0, points.Length);
        agent.SetDestination(points[_currentIndexPoint].position);
    }
    
}
