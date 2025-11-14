using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class PlayerInventoryUI : NetworkBehaviour
{
    [SerializeField] private PlayerInventory playerInventory;
    [SerializeField] private Image weaponImageUI;
    [SerializeField] private TextMeshProUGUI bulletsText;
    
    private BaseWeapons _currentWeapon;
    
    
    public override void OnNetworkSpawn()
    {
        weaponImageUI.enabled = false;
        bulletsText.enabled = false;
        
        if (!IsOwner) return;
        
        weaponImageUI.enabled = true;
        bulletsText.enabled = true;
        weaponImageUI.sprite = null;
        bulletsText.SetText(string.Empty);
        
        playerInventory.OnWeaponChanged += PlayerInventory_OnWeaponChanged;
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
            weaponImageUI.sprite = null;
            bulletsText.SetText(string.Empty);
            return;
        }
        
        weaponImageUI.sprite = _currentWeapon.WeaponData != null ? _currentWeapon.WeaponData.image : null;
        
        _currentWeapon.OnAmmoChanged += BaseWeapon_OnAmmoChanged;
        BaseWeapon_OnAmmoChanged(_currentWeapon.WeaponData.bullets);
    }

    private void BaseWeapon_OnAmmoChanged(float currentAmmo)
    {
        bulletsText.SetText(currentAmmo.ToString());
    }


    public override void OnNetworkDespawn()
    {
        if (!IsOwner) return;

        playerInventory.OnWeaponChanged -= PlayerInventory_OnWeaponChanged;

        if (_currentWeapon != null)
        {
            _currentWeapon.OnAmmoChanged -= BaseWeapon_OnAmmoChanged;
            _currentWeapon = null;
        }
    }
}
