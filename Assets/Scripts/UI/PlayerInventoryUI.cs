using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class PlayerInventoryUI : NetworkBehaviour
{
    [SerializeField] private PlayerInventory playerInventory;
    [SerializeField] private PlayerDash playerDash;
    [SerializeField] private PlayerStateDriver player;
    
    [SerializeField] private PlayerColorLookUp playerColorLookUp;
    [SerializeField] private TextMeshProUGUI bulletsText;
    
    [SerializeField] private Slider dashStaminaSlider;
    [SerializeField] private Image dashStaminaImage;
    
    [SerializeField] private GameObject ScreenCanvas;
    
    private BaseWeapons _currentWeapon;
    private Color _playerColor;
    
    
    public override void OnNetworkSpawn()
    {
        bulletsText.enabled = false;
        
        if (!IsOwner)
        {
            ScreenCanvas.SetActive(false);
            return;
        }
        
        bulletsText.SetText(string.Empty);
        playerInventory.OnWeaponChanged += PlayerInventory_OnWeaponChanged;
        
        ColorIndex_OnValueChanged(-1, player.colorIndex.Value);
        player.colorIndex.OnValueChanged += ColorIndex_OnValueChanged;
        
        dashStaminaSlider.value = 1f;
        playerDash.OnDashCooldownChanged += PlayerDash_OnDashCooldownChanged;
    }
    
    private void ColorIndex_OnValueChanged(int oldColorIndex, int newColorIndex)
    {
        _playerColor = playerColorLookUp.GetColorByIndex(newColorIndex);
        dashStaminaImage.color = _playerColor;
    }
    
    private void PlayerInventory_OnWeaponChanged(BaseWeapons baseWeapon)
    {
        if (_currentWeapon != null)
        {
            _currentWeapon.OnAmmoChanged -= BaseWeapon_OnAmmoChanged;
        }

        _currentWeapon = baseWeapon;

        if (_currentWeapon == null)
        {
            bulletsText.SetText(string.Empty);
            return;
        }
            
        bulletsText.color = _playerColor;
        bulletsText.enabled = true;
        
        _currentWeapon.OnAmmoChanged += BaseWeapon_OnAmmoChanged;
        
        BaseWeapon_OnAmmoChanged(_currentWeapon.WeaponData.bullets);
    }

    
    private void BaseWeapon_OnAmmoChanged(float currentAmmo)
    {
        bulletsText.SetText(currentAmmo.ToString());
    }

    private void PlayerDash_OnDashCooldownChanged(float value)
    {
        dashStaminaSlider.value = value;
    }

    public override void OnNetworkDespawn()
    {
        if (!IsOwner) return;

        playerInventory.OnWeaponChanged -= PlayerInventory_OnWeaponChanged;
        playerDash.OnDashCooldownChanged -= PlayerDash_OnDashCooldownChanged;

        if (_currentWeapon != null)
        {
            _currentWeapon.OnAmmoChanged -= BaseWeapon_OnAmmoChanged;
            _currentWeapon = null;
        }
    }
}
