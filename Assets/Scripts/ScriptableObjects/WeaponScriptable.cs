using UnityEngine;

[CreateAssetMenu(fileName = "WeaponScriptable", menuName = "Scriptable Objects/WeaponScriptable")]
public class WeaponScriptable : ScriptableObject
{
    [Header("WeaponScriptable Settings")]
    public float shootInterval = 0.1f;
    public bool fullAuto = false;
    public float bulletDamage = 10;
    public float bulletTravelDistance = 1000;
    public int MagazineCapacity = 30;
    public int MagazineBullets = 30;
    public LayerMask hitLayers;
    public GameObject Flash;

    // Created on script start
    public Bullet bullet;
    public Magazine magazine;

    private void OnEnable()
    {
        this.bullet = new(this.bulletDamage, this.bulletTravelDistance);
        this.magazine = new(this.MagazineCapacity, this.MagazineBullets, this.bullet);
    }
}
