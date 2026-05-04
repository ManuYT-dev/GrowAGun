using System;
using UnityEngine;

public class Skateboard: Item
{
    [SerializeField] float gravity = 9.81f;
    [SerializeField] float default_acceleration = 1f;
    [SerializeField] float start_speed = 6f;
    [SerializeField] float max_speed = 10f;
    [SerializeField] float jumpheight = 4f;
    [SerializeField] float dpi = 15f;
    [SerializeField] bool used = false;
    [SerializeField] Camera tpscamera;
    private Entity player;
    private Transform foot;
    private Transform hand;
    Skateboard() { }

    protected override void Start()
    {
        base.Start();
        PlayerInputsUseCases();
        player = GameObject.FindWithTag("Player").GetComponent<Entity>();
        foot = player.GetComponent<Entity>().transform.Find("Foot");
        hand = player.GetComponent<Entity>().transform.Find("Hand");

    }
    protected override void Update()
    {
        base.Update();
        //Movement();

    }

    public override void UnEquip()
    {
        this.transform.Rotate(0f, -90f, 0f);
        GlobalVariables.CurrentSpeed = GlobalVariables.DefaultSpeedPlayer;
        Debug.Log("Skate Rotated back");
        base.UnEquip();
        used = false;
    }

    private void Movement()
    {
        throw new NotImplementedException();
    }

    public void PlayerInputsUseCases()
    {
        InputHandler.Player.Attack.performed += _ => { if (IsEquipped == true) Use(); };
        
    }

    public void Use()
    {
        this.used = !this.used;
        if (this.used)
        {
            this.Equip(foot);
            this.transform.Rotate(0f, 90f, 0f);
            GlobalVariables.CurrentSpeed = GlobalVariables.SkateboardSpeed;
        }
        else
        {
            this.transform.Rotate(0f, -90f, 0f);
            this.Equip(hand);          
            GlobalVariables.CurrentSpeed = GlobalVariables.DefaultSpeedPlayer;
        }
    }
}
