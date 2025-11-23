using UnityEngine;

public class CutsceneShakeCamera : MonoBehaviour
{
    [SerializedField] private CinemachineImpulseSource impulseSource;
    
    public void ShakeCamera()
    {
        impulseSource.GenerateImpulse();
    }
}
