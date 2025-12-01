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

    [SerializeField] private GameObject rebindMenu;
    [SerializeField] private GameObject closeMenuButton;
    
    private const string _sensibilityKey = "MouseSensibility";
    private const string _aimSensibilityKey = "AimMouseSensibility";
    
    private float _sensibility;
    private float _aimSensibility;
    
    
    private void OnEnable()
    {
        _sensibility = PlayerPrefs.GetFloat(_sensibilityKey, 0.5f);
        _aimSensibility = PlayerPrefs.GetFloat(_aimSensibilityKey, 0.5f);
        
        sensibilitySlider.value = _sensibility;
        aimSensibilitySlider.value = _aimSensibility;
        
        UpdateSensibilityText(sensibilityValueText, _sensibility);
        UpdateSensibilityText(aimSensibilityValueText, _aimSensibility);
        
        SensibilitySlider_OnSensibilityChanged(_sensibility);
        AimSensibilitySlider_OnSensibilityChanged(_aimSensibility);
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
    
    public void CloseOptionsMenu()
    {
        gameObject.SetActive(false);
    }
    
    public void OpenRebindMenu()
    {
        rebindMenu.SetActive(true);
        closeMenuButton.SetActive(false);
    }
    
    public void CloseRebindMenu()
    {
        closeMenuButton.SetActive(true);
        rebindMenu.SetActive(false);
    }
}
