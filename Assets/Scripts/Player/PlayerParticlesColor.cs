using Unity.Netcode;
using UnityEngine;

public class PlayerParticlesColor : MonoBehaviour
{
    [SerializeField] private PlayerColorLookUp playerColorLookUp;
    [SerializeField] private ParticleSystem[] particleSystemComponents;
    
    public int CurrentColorIndex => _currentColorIndex;
    
    private Color _particlesColor;
    private int _currentColorIndex;
    
    public void SetParticlesColorByIndex(int colorIndex)
    {
        _currentColorIndex = colorIndex;
        _particlesColor = playerColorLookUp.GetColorByIndex(colorIndex);

        foreach (ParticleSystem particles in particleSystemComponents)
        {
            var mainParticles = particles.main;
            mainParticles.startColor = _particlesColor;
        }
    }

    public void SetColorIndex(int colorIndex)
    {
        _currentColorIndex = colorIndex;
    }
}
