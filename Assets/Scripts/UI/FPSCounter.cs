using TMPro;
using UnityEngine;

public class FPSCounter : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI fpsText;
    
    private float _deltaTimeSmoothed = 0f;
    private const float SmoothFactor = 0.1f; 

    private void Update()
    {

        _deltaTimeSmoothed += (Time.unscaledDeltaTime - _deltaTimeSmoothed) * SmoothFactor;
        
        float fps = 1.0f / _deltaTimeSmoothed;
        
        fpsText.SetText($"FPS: {Mathf.RoundToInt(fps)}");
    }
}

