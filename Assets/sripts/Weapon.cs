using System;
using UnityEngine;

public class Weapon : Item
{
    [Header("Weapon Settings")]
    [SerializeField] GameObject bullet_prefab;
    [Range(0.0001f, 5f)][SerializeField] float shootInterval;

    private Transform bullet_spawn;
    private float lastShoot = float.MinValue;
    private InputHandler inputHandler;

    protected override void Start()
    {
        this.inputHandler = new();
        base.Start();  // Parents start callen

        this.bullet_spawn = this.transform.Find("bullet_spawn");
        if (this.bullet_spawn == null)
            throw new Exception("Wapons bullet_spawn is null");
    }

    protected override void Update()
    {
        base.Update();  // Parents update callen
        
        if (this.inputHandler.Player.Attack.triggered && this.IsEquipped)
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
