using TMPro;
using UnityEngine;

public class UIWeaponManager : MonoBehaviour
{
    [Header("WeaponScriptable UI")]

    public TextMeshProUGUI TextGunName;
    public TextMeshProUGUI TextAmmoStats;

    public void UpdateTextDesigns(Weapon activeWeapon)
    {
        this.SetUIVisibility(true);

        if (this.TextGunName != null)
            this.TextGunName.text = activeWeapon.ItemName;

        if (this.TextAmmoStats != null)
        {
            this.TextAmmoStats.text = $"Ammo: {activeWeapon.currentAmmoCount}/{activeWeapon.MaxAmmo}";

            int halfAmmo = Mathf.FloorToInt(activeWeapon.MaxAmmo / 2);
            if (halfAmmo < activeWeapon.currentAmmoCount)
            {
                this.TextAmmoStats.color = Color.white;
            }
            else
            {
                // Gemini Start: Fix my calculation if its 0
                float ammoPercentage = halfAmmo != 0 ? (float)activeWeapon.currentAmmoCount / halfAmmo : 0;
                ammoPercentage = Mathf.Clamp01(ammoPercentage);
                this.TextAmmoStats.color = Color.Lerp(Color.red, Color.white, ammoPercentage);
                // Gemini end
            }
        }
    }

    public void SetUIVisibility(bool showUI)
    {
        if (this.gameObject == null) 
            return;

        this.gameObject.SetActive(showUI);
    }
}
