using Unity.Netcode;
using UnityEngine;

public class CollectableWallet : NetworkBehaviour
{
    public NetworkVariable<int> totalCollectables = new NetworkVariable<int>(0);
    
    private void OnTriggerEnter(Collider collider)
    {
        if (!collider.TryGetComponent<Collectable>(out Collectable collectable)) return;
        
        int collectedValue = collectable.Collect();

        if (!IsServer) return;
        
        totalCollectables.Value += collectedValue;
    }
    
    public void SpendCoins(int coins)
    {
        totalCollectables.Value -= coins;
    }
}
