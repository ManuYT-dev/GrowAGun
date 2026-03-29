using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Weapon : MonoBehaviour
{
    private Transform cube_bullet_spawn { get; set;}
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        this.cube_bullet_spawn = transform.Find("bullet_spawn");
        if (this.cube_bullet_spawn == null)
            throw new Exception("Wapons bullet_spawn is null");
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown((int)MouseButton.Left))
        {
            this.Shoot();
        }
    }

    void Shoot()
    {
        Vector3 position_spawner = cube_bullet_spawn.position;
        Vector3 facing = cube_bullet_spawn.forward;
        GameObject myCube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        myCube.transform.position = position_spawner + facing*3;
        myCube.transform.rotation = cube_bullet_spawn.rotation;
        myCube.name = "TestWuerfel";
    }
}
