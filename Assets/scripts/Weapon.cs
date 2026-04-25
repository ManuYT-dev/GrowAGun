using System;
using UnityEngine;

public class Weapon : Item
{
    [Header("Weapon Settings")]
    [SerializeField] GameObject bullet_prefab;
    [Range(0.0001f, 5f)][SerializeField] float shootInterval;

    private Transform bullet_spawn;
    private float lastShoot = float.MinValue;

    protected override void Start()
    {
        base.Start();  // Parents start callen
        this.textHeightOffset = 0f;

        this.bullet_spawn = this.transform.Find("bullet_spawn");
        if (this.bullet_spawn == null)
            throw new Exception("Wapons bullet_spawn is null");
    }

    protected override void Update()
    {
        base.Update();  // Parents update callen
        
        if (InputHandler.Player.Attack.triggered && this.IsEquipped)
        {
            this.Shoot();
        }
    }

    void Shoot()
    {
        if (this.lastShoot + this.shootInterval < Time.time)
        {
            Instantiate(this.bullet_prefab, this.bullet_spawn.position, this.bullet_spawn.rotation);  // Creats a new bullet
            this.lastShoot = Time.time;
        }
    }
}
