using Newtonsoft.Json;
using UnityEngine;


[System.Serializable]
public class Weapon : Item
{
    [Header("Weapon Settings")]
    [JsonIgnore] [SerializeField] public LayerMask hitLayers = Physics.AllLayers; // Gemini Start: Wie kann ich nach bestimmten hitLayern filtern
    [JsonIgnore] [SerializeField] private bool _readyToShot;
    [JsonIgnore] [SerializeField] protected float shootInterval;
    [JsonIgnore] [SerializeField] protected bool fullAuto;

    [JsonIgnore] [SerializeReference] public Magazine magazine;
    [JsonIgnore] [SerializeReference] private Bullet BulletType;
    [JsonIgnore] [SerializeReference] private Transform bulletSpawn;

    // Class settings

    private int AmmoCount = -1;
    [JsonProperty] public int currentAmmoCount
    {
        get
        {
            return this.magazine != null ? this.magazine.AmmoLeft : -1;
        }
        private set
        {
            AmmoCount = value;

            if (this.magazine != null && value != -1)
            {
                this.magazine = new Magazine(this.magazine.MaxAmmo, value, this.magazine.AmmoType);
            }
        }
    }

    [JsonIgnore] public bool ReadyToShot => this.lastShoot + this.shootInterval <= Time.time;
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
            Vector3 playerOrigin = GlobalVariables.Instance.TPCamera.transform.position;
            Vector3 playerDirection = GlobalVariables.Instance.TPCamera.transform.forward;
            this.Shoot(playerOrigin, playerDirection);
            if (!this.fullAuto) this.isShooting = false;
        }
    }

    private void InitiateInputs()
    {
        InputHandler.Items.Primary.performed += _ => { if (this.worldItem.IsEquipped) isShooting = true; };
        InputHandler.Items.Primary.canceled += _ => isShooting = false;
        InputHandler.Weapons.Reload.performed += _ => this.Reload(this.magazine.MaxAmmo, this.BulletType);
        Debug.Log("[i] Weapon inputs initiated");
    }

    public void Shoot(Vector3 position, Vector3 direction)
    {
        if (!this.worldItem.IsEquipped) return;
        if (!this.ReadyToShot) return;

        if (!this.magazine.TryTakeBullet(out Bullet bulletType))
        {
            Debug.Log("Trying to shoot with no ammo left");
            return;
        }

        bulletType.Shoot(position, direction, this.hitLayers, shootSound: this.weaponScriptable.shootSound);
        this.lastShoot = Time.time;

        Object.Instantiate(this.Flash, this.bulletSpawn.position, this.worldItem.transform.rotation);
        Debug.Log("[i] Bullet shot from gun");
    }

    public void Shoot(Vector3 position, Vector3 direction, float spread)
    {
        if (!this.worldItem.IsEquipped) return;
        if (!this.ReadyToShot) return;

        // Gemini start how can i add spread to a gun
        Quaternion perfectAim = Quaternion.LookRotation(direction);
        float randomX = Random.Range(-spread, spread);
        float randomY = Random.Range(-spread, spread);

        Quaternion spreadRotation = Quaternion.Euler(randomX, randomY, 0);
        direction = perfectAim * spreadRotation * Vector3.forward;
        // Gemini end

        this.Shoot(position, direction);
    }

    public void Reload(int ammoCount, Bullet bulletType)
    {
        this.magazine.Refill(ammoCount, bulletType);
    }
}
