using System;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    [SerializeField] GameObject bullet_prefab;
    [Range(0.0001f, 5f)] [SerializeField] float shootInterval;
    private Transform bullet_spawn;
    private Collider pickupCollider;  // The collider of the Weapons pickup range.
    private float lastShoot = float.MinValue;

    void Start()
    {
        this.pickupCollider = this.GetComponent<Collider>();
        this.bullet_spawn = this.transform.Find("bullet_spawn");
        if (this.bullet_spawn == null)
            throw new Exception("Wapons bullet_spawn is null");
    }

    void Update()
    {
        if (Input.GetButtonDown("Shoot") && this.GetComponent<Item>().isEquipped)
        {
            this.Shoot();
        }
    }

    void Shoot()
    {
        if (this.lastShoot + this.shootInterval < Time.time)
        {
            GameObject newBullet = Instantiate(this.bullet_prefab, this.bullet_spawn.position, this.bullet_spawn.rotation);  // Creats a new bullet
            Bullet bullet_script = newBullet.GetComponent<Bullet>();
            bullet_script.SetParentCollider(pickupCollider);
            lastShoot = Time.time;
        }
    }
}
