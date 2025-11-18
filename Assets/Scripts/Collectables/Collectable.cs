using Unity.Netcode;
using UnityEngine;

public abstract class Collectable : NetworkBehaviour
{
    [SerializeField] private GameObject gfx;
    protected int _collectableValue = 10;
    protected bool _alreadyCollected;
    
    public abstract int Collect();

    public void SetValue(int value)
    {
        _collectableValue = value;
    }

    protected void Show(bool show)
    {
        gfx.SetActive(show);
    }
}
