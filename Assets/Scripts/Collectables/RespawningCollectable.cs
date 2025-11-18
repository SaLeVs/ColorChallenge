using UnityEngine;

public class RespawningCollectable : Collectable
{
    

    public override int Collect()
    {
        if (!IsServer)
        {
            Show(false);
            return 0;
        }

        if (_alreadyCollected) return 0;
        
        _alreadyCollected = true;
        
        return _collectableValue;
    }
}
