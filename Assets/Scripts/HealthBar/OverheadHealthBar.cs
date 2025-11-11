using Sortify;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class OverheadHealthBar : HealthBarBase
{
    [BetterHeader("References")]
    [SerializeField] private GameObject healthBarContent;
    [SerializeField] private Image healthBarImage;


    protected override void Start()
    {
        base.Start();

        if (healthComponent.IsOwner)
        {
            healthBarContent.SetActive(false);
        }

    }

    protected override void Health_OnHealthChanged(float previousValue, float newValue)
    {
        healthBarImage.fillAmount = newValue / healthComponent.MaxHealth;
    }
    
}
