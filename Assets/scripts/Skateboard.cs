using System;
using UnityEngine;

public class Skateboard: Item
{
    [SerializeField] float default_acceleration = 3f;
    [SerializeField] float max_speed = 20f;
    [SerializeField] bool used = false;
    private Entity player;
    private Transform foot;
    private Transform hand;
    private bool moving;
    private Vector2 vector2;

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
        Movement();
    }

    public override void UnEquip()
    {
        this.transform.Rotate(0f, -90f, 0f);
        GlobalVariables.CurrentSpeed = GlobalVariables.DefaultSpeedPlayer;
        base.UnEquip();
        this.used = false;
    }

    private void Movement()
    {
        if (moving)
        {
            if (vector2.y > 0)
            {
                GlobalVariables.CurrentSpeed += default_acceleration * Time.deltaTime;
            }
            else if (vector2.y < 0)
            {
                GlobalVariables.CurrentSpeed -= default_acceleration * Time.deltaTime;
            }            
        }
        else if (vector2.y == 0)
        {
            GlobalVariables.CurrentSpeed -= 1f * Time.deltaTime;
        }
        GlobalVariables.CurrentSpeed = Math.Clamp(GlobalVariables.CurrentSpeed, 0, 20);

    }

    public void PlayerInputsUseCases()
    {
        InputHandler.Player.Attack.performed += _ => { if (IsEquipped) Use(); };
        InputHandler.Player.Move.performed += _ => { if (used) vector2 = _.ReadValue<Vector2>(); moving = true;};
        InputHandler.Player.Move.canceled += _ => { if (used) vector2.y = 0; vector2.x = 0 ; moving = false; };
    }

    public void Use()
    {
        this.used = !this.used;
        if (this.used)
        {
            this.Equip(foot);
            this.transform.Rotate(0f, 90f, 0f);
            GlobalVariables.CurrentSpeed = GlobalVariables.DefaultSpeedSkateboard;
        }
        else
        {
            this.transform.Rotate(0f, -90f, 0f);
            this.Equip(hand);          
            GlobalVariables.CurrentSpeed = GlobalVariables.DefaultSpeedPlayer;
        }
    }
}
