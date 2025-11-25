using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OptionsMenu : MonoBehaviour
{
    
    public static event Action<float> OnSensibilityChanged;
    public static event Action<float> OnAimSensibilityChanged;
    
    [SerializeField] private Slider sensibilitySlider;
    [SerializeField] private Slider aimSensibilitySlider;
    
    [SerializeField] private TextMeshProUGUI sensibilityValueText;
    [SerializeField] private TextMeshProUGUI aimSensibilityValueText;
    
    private const string _sensibilityKey = "MouseSensibility";
    private const string _aimSensibilityKey = "AimMouseSensibility";
    
    private void OnEnable()
    {
        float savedSensibility = PlayerPrefs.GetFloat(_sensibilityKey, 1f);
        float savedAimSensibility = PlayerPrefs.GetFloat(_aimSensibilityKey, 1f);
        
        sensibilitySlider.value = savedSensibility;
        aimSensibilitySlider.value = savedAimSensibility;
        
        UpdateSensibilityText(sensibilityValueText, savedSensibility);
        UpdateSensibilityText(aimSensibilityValueText, savedAimSensibility);
        
        SensibilitySlider_OnSensibilityChanged(savedSensibility);
        AimSensibilitySlider_OnSensibilityChanged(savedAimSensibility);
    }

    public void SensibilitySlider_OnSensibilityChanged(float sensibilityValue)
    {
        PlayerPrefs.SetFloat(_sensibilityKey, sensibilityValue);
        UpdateSensibilityText(sensibilityValueText, sensibilityValue);
        OnSensibilityChanged?.Invoke(sensibilityValue);
    }
    
    public void AimSensibilitySlider_OnSensibilityChanged(float aimSensibilityValue)
    {
        PlayerPrefs.SetFloat(_aimSensibilityKey, aimSensibilityValue);
        UpdateSensibilityText(aimSensibilityValueText, aimSensibilityValue);
        OnAimSensibilityChanged?.Invoke(aimSensibilityValue);
    }

    private void UpdateSensibilityText(TextMeshProUGUI sensibilityText,float savedSensibility)
    {
        sensibilityText.SetText(savedSensibility.ToString("F2"));
    }
    
    
}
