using Newtonsoft.Json;
using UnityEngine;
using System.Runtime.Serialization;


[System.Serializable]
public class Weapon : Item
{
    [Header("Weapon Settings")]
    [JsonIgnore] [SerializeField] protected float shootInterval;
    [JsonIgnore] [SerializeField] protected bool fullAuto;
    [JsonIgnore] [SerializeField] private LayerMask hitLayers; // Gemini Start: Wie kann ich nach bestimmten hitLayern filtern

    [JsonIgnore] [SerializeReference] private Bullet BulletType;
    [JsonIgnore] [SerializeReference] private Magazine magazine;
    [JsonIgnore] [SerializeReference] private Transform bulletSpawn;

    private int AmmoCount = -1;
    [JsonProperty] private int currentAmmoCount
    {
        get
        {
            return this.magazine != null ? this.magazine.AmmoLeft : -1;
        }
        set
        {
            AmmoCount = value;

            if (this.magazine != null && value != -1)
            {
                this.magazine = new Magazine(this.magazine.MaxAmmo, value, this.magazine.AmmoType);
            }
        }
    }

    [JsonIgnore] private float lastShoot = float.MinValue;
    [JsonIgnore] private bool isShooting = false;
    [JsonIgnore] private Object Flash;
    [JsonIgnore] private WeaponScriptable weaponScriptable;

    protected Weapon(): base() { }

    public Weapon(ItemScriptable itemScriptable): base(itemScriptable)
    {
        this.Setup(itemScriptable);
    }

    public Weapon(ItemScriptable itemScriptable, WorldItem worldItem): base(itemScriptable, worldItem)
    {
        this.Setup(itemScriptable);
    }

    private void Setup(ItemScriptable itemScriptable)
    {
        this.weaponScriptable = itemScriptable as WeaponScriptable;

        if (weaponScriptable != null)
        {
            this.fullAuto = this.weaponScriptable.fullAuto;
            this.shootInterval = this.weaponScriptable.shootInterval;
            this.BulletType = this.weaponScriptable.bullet;
            this.hitLayers = this.weaponScriptable.hitLayers;
            this.magazine = this.weaponScriptable.magazine;
            this.Flash = this.weaponScriptable.Flash;
        }

        this.bulletSpawn = this.worldItem.transform.Find("bullet_spawn");
        if (this.bulletSpawn == null)
            throw new System.Exception("Weapons bullet_spawn is null");

        if (this.AmmoCount != -1 && this.magazine != null)
        {
            this.magazine = new(this.magazine.MaxAmmo, this.AmmoCount, this.magazine.AmmoType);
        }

        this.InitiateInputs();
        Debug.Log("[i] New weapon created");
    }

    protected override void OnUpdate()
    {
        if (isShooting)
        {
            this.Shoot();
            if (!this.fullAuto) this.isShooting = false;
        }
    }

    private void InitiateInputs()
    {
        InputHandler.Player.Attack.performed += _ => { if (this.worldItem.IsEquipped) isShooting = true; };
        InputHandler.Player.Attack.canceled += _ => isShooting = false;
        InputHandler.Player.Reload.performed += _ => this.magazine.Refill(this.magazine.MaxAmmo, this.BulletType);
        Debug.Log("[i] Weapon inputs initiated");
    }

    private void Shoot()
    {
        if (!this.worldItem.IsEquipped) return;
        if (this.lastShoot + this.shootInterval > Time.time) return;

        if (!this.magazine.TryTakeBullet(out Bullet bulletType))
        {
            Debug.Log("Trying to shoot with no ammo left");
            return;
        }
        bulletType.Shoot(GlobalVariables.Instance.TPCamera.transform.position, GlobalVariables.Instance.TPCamera.transform.forward, this.hitLayers);
        this.lastShoot = Time.time;

        Object.Instantiate(this.Flash, this.bulletSpawn.position, this.worldItem.transform.rotation);
        Debug.Log("[i] Bullet shot from gun");
    }
}
