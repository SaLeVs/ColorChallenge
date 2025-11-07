using System.Collections.Generic;
using UnityEngine;

public static class WeaponListUtils
{
    public static List<int> GetItemIdsByRarity(WeaponListSO list, WeaponRarity rarity)
    {
        List<int> matchingIds = new();
        
        foreach (var weapon in list.weapons)
        {
            if (weapon.rarity == rarity)
                matchingIds.Add(weapon.itemId);
        }
        return matchingIds;
    }

    public static WeaponDataSO GetWeaponByItemId(WeaponListSO list, int itemId)
    {
        foreach (WeaponDataSO weapon in list.weapons)
        {
            if (weapon.itemId == itemId)
                return weapon;
        }

        Debug.LogError($"WeaponListUtils - itemId: {itemId} not found.");
        return null;
    }
}
