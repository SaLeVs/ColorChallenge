using Unity.Netcode;
using UnityEngine;

public class PlayerParticlesColor : NetworkBehaviour
{
    [SerializeField] private PlayerColorLookUp playerColorLookUp;
    [SerializeField] private ParticleSystem[] particleSystemComponents;

    private Color _particlesColor;
    
    public void SetParticlesColorByIndex(int colorIndex)
    {
        _particlesColor = playerColorLookUp.GetColorByIndex(colorIndex);

        foreach (ParticleSystem particles in particleSystemComponents)
        {
            var mainParticles = particles.main;
            mainParticles.startColor = _particlesColor;
        }
    }
}
