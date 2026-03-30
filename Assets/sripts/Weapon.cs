using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Weapon : MonoBehaviour
{
    public GameObject bullet_prefab;
    private Transform cube_bullet_spawn { get; set;}
    private Collider pickupCollider;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        this.pickupCollider = GetComponent<Collider>();
        this.cube_bullet_spawn = transform.Find("bullet_spawn");
        if (this.cube_bullet_spawn == null)
            throw new Exception("Wapons bullet_spawn is null");
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown((int)MouseButton.Left) && this.GetComponent<Item>().IsEquiped())
        {
            this.Shoot();
        }
    }

    void Shoot()
    {
        Vector3 position_spawner = cube_bullet_spawn.position;
        Vector3 facing = cube_bullet_spawn.forward;
        GameObject newBullet = Instantiate(bullet_prefab, position_spawner, cube_bullet_spawn.rotation);
        Bullet bullet_script = newBullet.GetComponent<Bullet>();
        bullet_script.SetParentCollider(pickupCollider);
    }
}
