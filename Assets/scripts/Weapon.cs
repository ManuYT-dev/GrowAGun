using Autodesk.Fbx;
using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class Weapon : Item
{
    [Header("Weapon Settings")]
    [SerializeField] GameObject bullet_prefab;
    [Range(0.0001f, 5f)][SerializeField] float shootInterval;
    [SerializeField] bool fullAuto = true;
    [SerializeField] Camera fpcamera;

    public int ammo;
    private Magazine magazine;
    private Transform bullet_spawn;
    private float lastShoot = float.MinValue;
    private bool isShooting = false;

    protected override void Start()
    {
        base.Start();  // Parents start callen
        this.textHeightOffset = 0f;
        this.magazine = new(30, 30, bullet_prefab);

        this.bullet_spawn = this.transform.Find("bullet_spawn");
        if (this.bullet_spawn == null)
            throw new Exception("Wapons bullet_spawn is null");

        this.InitiateInputs();
    }

    protected override void Update()
    {
        this.ammo = magazine.AmmoLeft;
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
        InputHandler.Player.Reload.performed += _ => this.magazine.Refill(this.magazine.MaxAmmo, this.bullet_prefab);
    }

    private void Shoot()
    {
        if (!this.IsEquipped) return;
        if (this.lastShoot + this.shootInterval > Time.time) return;

        if (!this.magazine.TryTakeBullet(out GameObject bulletPrefab))
        {
            Debug.Log("Trying to shoot with no ammo left");
            return;
        }

        Ray gunRay = new Ray(fpcamera.transform.position, fpcamera.transform.forward);
        // QueryTriggerInteraction.Ignore ignoriert alle Collider die isTrigger an haben
        // Physics.DefaultRaycastLayers erlaubt alle Layer kann aber verwendet werden um besser zu filtern
        if (Physics.Raycast(gunRay, out RaycastHit hitInfo, 1000f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            Debug.DrawLine(fpcamera.transform.position, fpcamera.transform.position + fpcamera.transform.forward * 100f, Color.black, 10f);
            Debug.Log(hitInfo);
            if (hitInfo.collider.gameObject.TryGetComponent(out Entity enemy))
            {
                enemy.TakeDamage(10);
            }
        }

        Instantiate(bulletPrefab, this.bullet_spawn.position, this.bullet_spawn.rotation);  // Creats a new bullet
        this.lastShoot = Time.time;
    }
}
