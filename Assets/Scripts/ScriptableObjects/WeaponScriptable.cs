using UnityEngine;

[CreateAssetMenu(fileName = "WeaponScriptable", menuName = "Inventory/WeaponScriptable")]
public class WeaponScriptable : ItemScriptable
{
    [Header("WeaponScriptable Settings")]
    public bool fullAuto = false;
    public float shootInterval = 0.1f;
    public float bulletDamage = 10;
    public float bulletTravelDistance = 1000;
    public int MagazineCapacity = 30;
    public int MagazineBullets = 30;
    public GameObject Flash;
    public AudioDataScriptable shootSound;
    public AudioDataScriptable reloadSound;

    // Created on script start
    public Bullet bullet;
    [SerializeReference] public Magazine magazine;

    private void OnEnable()
    {
        this.bullet = new(this.bulletDamage, this.bulletTravelDistance);
        this.magazine = new(this.MagazineCapacity, this.MagazineBullets, this.bullet);
    }
}
