using System;
using Unity.Cinemachine;
using UnityEngine;

public class CutsceneShakeCamera : MonoBehaviour
{
    [SerializeField] private CinemachineImpulseSource impulseSource;
    
    private void OnEnable()
    {
        impulseSource.GenerateImpulse();
    }
}
