using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Weapon : Item
{
    [Header("Weapon Settings")]
    [SerializeField] GameObject bullet_prefab;
    [Range(0.0001f, 5f)][SerializeField] float shootInterval;
    [SerializeField] bool fullAuto = true;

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
    }

    protected void Shoot()
    {
        if (!this.IsEquipped) return;
        if (this.lastShoot + this.shootInterval < Time.time)
        {
            Instantiate(this.bullet_prefab, this.bullet_spawn.position, this.bullet_spawn.rotation);  // Creats a new bullet
            this.lastShoot = Time.time;
        }
    }
}
