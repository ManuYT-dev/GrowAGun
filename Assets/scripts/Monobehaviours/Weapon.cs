using UnityEngine;


public class Weapon : WorldItem
{
    [Header("Weapon Settings")]
    [Range(0.0001f, 5f)][SerializeField] protected float shootInterval;
    [SerializeField] protected bool fullAuto = true;
    [SerializeField] private LayerMask hitLayers;

    private Bullet BulletType;
    private Magazine magazine;
    private Transform bullet_spawn;
    private float lastShoot = float.MinValue;
    private bool isShooting = false;
    private Object Flash;

    protected override void Start()
    {
        base.Start();  // Parents start callen
        this.textHeightOffset = 0f;
        this.BulletType = new(10, 1000);
        this.magazine = new(30, 30, this.BulletType);
        this.Flash = Resources.Load("MuzzleFlash");

        this.bullet_spawn = this.transform.Find("bullet_spawn");
        if (this.bullet_spawn == null)
            throw new System.Exception("Wapons bullet_spawn is null");

        this.InitiateInputs();
    }

    protected override void Update()
    {
        base.Update();  // Parents update callen

        if (isShooting)
        {
            this.Shoot();
            if (!this.fullAuto) this.isShooting = false;
        }
    }

    private void InitiateInputs()
    {
        InputHandler.Player.Attack.performed += _ => { if (this.IsEquipped) isShooting = true; };
        InputHandler.Player.Attack.canceled += _ => isShooting = false;
        InputHandler.Player.Reload.performed += _ => this.magazine.Refill(this.magazine.MaxAmmo, this.BulletType);
    }

    private void Shoot()
    {
        if (!this.IsEquipped) return;
        if (this.lastShoot + this.shootInterval > Time.time) return;

        if (!this.magazine.TryTakeBullet(out Bullet bulletType))
        {
            Debug.Log("Trying to shoot with no ammo left");
            return;
        }
        bulletType.Shoot(GlobalVariables.TPCamera.transform.position, GlobalVariables.TPCamera.transform.forward, this.hitLayers);
        this.lastShoot = Time.time;

        Instantiate(this.Flash, this.bullet_spawn.position, this.transform.rotation);
    }
}
