using UnityEditor.UIElements;
using UnityEngine;


[System.Serializable]
public class Weapon: Item
{
    [Header("Weapon Settings")]
    [Range(0.0001f, 5f)][SerializeField] protected float shootInterval = 1f;
    [SerializeField] protected bool fullAuto = true;
    // Gemini Start: Wie kann ich nach bestimmten hitLayern filtern
    [SerializeField] private LayerMask hitLayers = ~LayerMask.GetMask("BulletsIgnore", "Player");
    // Gemini ende

    [SerializeReference] private Bullet BulletType;
    [SerializeReference] private Magazine magazine;
    [SerializeReference] private Transform bulletSpawn;
    private float lastShoot = float.MinValue;
    private bool isShooting = false;
    private Object Flash;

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
        this.BulletType = new(10, 1000);
        this.magazine = new(30, 30, this.BulletType);
        this.Flash = Resources.Load("MuzzleFlash");

        this.bulletSpawn = this.worldItem.transform.Find("bullet_spawn");
        if (this.bulletSpawn == null)
            throw new System.Exception("Wapons bullet_spawn is null");

        this.InitiateInputs();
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
        bulletType.Shoot(GlobalVariables.TPCamera.transform.position, GlobalVariables.TPCamera.transform.forward, this.hitLayers);
        this.lastShoot = Time.time;

        Object.Instantiate(this.Flash, this.bulletSpawn.position, this.worldItem.transform.rotation);
    }
}
