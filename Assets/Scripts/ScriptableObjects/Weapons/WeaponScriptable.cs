using UnityEngine;

[CreateAssetMenu(fileName = "WeaponScriptable", menuName = "Inventory/WeaponScriptable")]
public class WeaponScriptable : ItemScriptable
{
    [Header("WeaponScriptable Settings")]
    public bool fullAuto = false;
    public float shootInterval = 0.1f;
    public BulletType bulletType = BulletType.Null;
    public GameObject Flash;

    public AudioDataScriptable reloadSound;
    public AudioDataScriptable emptyMagazineReload;

    public float aimDuration = 1f;
    public float defaultIronSightDistanceZ = 0.6f;
    public float defaultIronSightFOV = 60f;
}
