using System;
using UnityEngine;

[System.Serializable]
public class Skateboard: Item
{
    [SerializeField] float default_acceleration = 6f;
    [SerializeField] float max_speed = 25f;
    private Entity player;
    private Transform foot;
    private Transform hand;
    private bool moving;
    private Vector2 vector2;
 
    public Skateboard(): base(IDToScriptable.GetObject(itemIDs.Skateboard))
    {
        PlayerInputsUseCases();
        this.worldItem.EventUpdate += this.OnUpdate;
        this.player = GameObject.FindWithTag("Player")?.GetComponent<Entity>();
        this.foot = player.GetComponent<Entity>().transform.Find("Foot");
        this.hand = player.GetComponent<Entity>().transform.Find("Hand");
    }

    public Skateboard(WorldItem worldItem) : base(IDToScriptable.GetObject(itemIDs.Skateboard), worldItem)
    {
        PlayerInputsUseCases();
        this.worldItem.EventUpdate += this.OnUpdate;
        this.player = GameObject.FindWithTag("Player")?.GetComponent<Entity>();
        this.foot = player.GetComponent<Entity>().transform.Find("Foot");
        this.hand = player.GetComponent<Entity>().transform.Find("Hand");
        this.worldItem.EventUnEquip += this.UnEquip;
    }

    protected override void OnUpdate()
    {
        if (GlobalVariables.SkateboardUsed) 
            Movement();
    }

    public void UnEquip()
    {
        if (GlobalVariables.SkateboardUsed)
        {
            this.worldItem.transform.Rotate(0f, -90f, 0f);
            GlobalVariables.CurrentSpeed = GlobalVariables.DefaultSpeedPlayer;
            GlobalVariables.SkateboardUsed = false;
        }     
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
            else if (vector2.y == 0)
            {
                GlobalVariables.CurrentSpeed -= 2f * Time.deltaTime;
            }
            GlobalVariables.CurrentSpeed = Math.Clamp(GlobalVariables.CurrentSpeed, 0, this.max_speed);
        }
        else if (vector2.y == 0)
        {
            GlobalVariables.CurrentSpeed -= 2f * Time.deltaTime;
        }
        GlobalVariables.CurrentSpeed = Math.Clamp(GlobalVariables.CurrentSpeed, 0, this.max_speed);

    }

    public void PlayerInputsUseCases()
    {
        InputHandler.Player.Attack.performed += _ => { if (worldItem.IsEquipped) Use(); Debug.Log("clicked"); };
        InputHandler.Player.Move.performed += _ => { if (GlobalVariables.SkateboardUsed) vector2 = _.ReadValue<Vector2>(); moving = true; };
        InputHandler.Player.Move.canceled += _ => { if (GlobalVariables.SkateboardUsed) vector2.y = 0; vector2.x = 0; moving = false; };
    }

    public void Use()
    {
        GlobalVariables.SkateboardUsed = !GlobalVariables.SkateboardUsed;
        if (GlobalVariables.SkateboardUsed)
        {
            worldItem.Equip(foot);
            worldItem.transform.Rotate(0f, 90f, 0f);
            GlobalVariables.CurrentSpeed = GlobalVariables.DefaultSpeedSkateboard;
        }
        else
        {
            worldItem.transform.Rotate(0f, -90f, 0f);
            worldItem.Equip(hand);
            GlobalVariables.CurrentSpeed = GlobalVariables.DefaultSpeedPlayer;
        }
    }
}
