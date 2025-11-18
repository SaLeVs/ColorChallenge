using Unity.Netcode;
using UnityEngine;

public class CollectableWallet : NetworkBehaviour
{
    [SerializeField] private BaseCollisionController collController;
    public NetworkVariable<int> totalCollectables = new NetworkVariable<int>(0);
    
    
    public override void OnNetworkSpawn()
    {
        collController.OnTriggerEvent += CollisionController_OnTriggerEvent;
    }

    private void CollisionController_OnTriggerEvent(Collider collider)
    {
        if (!collider.TryGetComponent<Collectable>(out Collectable collectable)) return;
        
        int collectedValue = collectable.Collect();

        if (!IsServer) return;
        
        totalCollectables.Value += collectedValue;
    }
}
