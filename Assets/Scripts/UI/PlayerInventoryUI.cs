using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class PlayerInventoryUI : NetworkBehaviour
{
    [SerializeField] private PlayerInventory playerInventory;
    [SerializeField] private Image weaponImageUI;
    [SerializeField] private TextMeshProUGUI bulletsText;
    
    
    public override void OnNetworkSpawn()
    {
        if (!IsOwner) return;
        
        playerInventory.OnWeaponChanged += PlayerInventory_OnWeaponChanged;
    }

    private void PlayerInventory_OnWeaponChanged(BaseWeapons baseWeapon)
    {
        baseWeapon.WeaponData.image = weaponImageUI.sprite;
        baseWeapon.OnAmmoChanged += BaseWeapon_OnAmmoChanged;
    }

    private void BaseWeapon_OnAmmoChanged(float currentAmmo)
    {
        bulletsText.SetText(currentAmmo.ToString());
    }


    public override void OnNetworkDespawn()
    {
        if (!IsOwner) return;
        
        playerInventory.OnWeaponChanged -= PlayerInventory_OnWeaponChanged;
    }
}
