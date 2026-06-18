using UnityEngine;

[CreateAssetMenu(fileName = "MagazineScriptable", menuName = "Weapon/MagazineScriptable")]
public class MagazineScriptable : AttachmentScriptable
{
    [Header("MagazineScriptable Settings")]
    public int MaxAmmo = 30;
    public int startingAmmo = 30;
    public float reloadTimeMultiplier = 1f;
    public BulletType allowedBulletType;
}
