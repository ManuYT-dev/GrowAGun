using UnityEngine;


[System.Serializable]
public class Weapon: Item
{
    [Header("Weapon Settings")]
    [Range(0.0001f, 5f)][SerializeField] protected float shootInterval;
    [SerializeField] protected bool fullAuto;
    // Gemini Start: Wie kann ich nach bestimmten hitLayern filtern
    [SerializeField] private LayerMask hitLayers;
    // Gemini ende

    [SerializeReference] private Bullet BulletType;
    [SerializeReference] private Magazine magazine;
    [SerializeReference] private Transform bulletSpawn;
    private float lastShoot = float.MinValue;
    private bool isShooting = false;
    private Object Flash;
    private WeaponScriptable weaponScriptable;

    public Weapon(): base(IDToScriptable.GetObject(itemIDs.Weapon))
    {
        this.Setup();
    }

    public Weapon(WorldItem worldItem): base(IDToScriptable.GetObject(itemIDs.Weapon), worldItem)
    {
        this.Setup();
    }

    private void Setup()
    {
        this.weaponScriptable = (WeaponScriptable)this.worldItem.ObjectSpecificScriptable;
        if (weaponScriptable != null)
        {
            this.fullAuto = this.weaponScriptable.fullAuto;
            this.shootInterval = this.weaponScriptable.shootInterval;
            this.BulletType = this.weaponScriptable.bullet;
            this.hitLayers = this.weaponScriptable.hitLayers;
            this.magazine = this.weaponScriptable.magazine;
        }

        this.Flash = Resources.Load("MuzzleFlash");

        this.bulletSpawn = this.worldItem.transform.Find("bullet_spawn");
        if (this.bulletSpawn == null)
            throw new System.Exception("Weapons bullet_spawn is null");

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
