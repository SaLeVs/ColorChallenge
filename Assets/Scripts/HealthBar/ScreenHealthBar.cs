using UnityEngine;
using UnityEngine.UI;

public class ScreenHealthBar : HealthBarBase
{
    [SerializeField] private Image healthBarImage;
    
    
    protected override void Start()
    {
        base.Start();
        
        if (!healthComponent.IsOwner)
        {
            gameObject.SetActive(false);
        }
    }

    
    protected override void Health_OnHealthChanged(float previousValue, float newValue)
    {
        healthBarImage.fillAmount = newValue / healthComponent.MaxHealth;
    }
}
