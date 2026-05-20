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
        Debug.Log("[i] New skateboard created");
    }

    public Skateboard(WorldItem worldItem) : base(IDToScriptable.GetObject(itemIDs.Skateboard), worldItem)
    {
        PlayerInputsUseCases();
        this.worldItem.EventUpdate += this.OnUpdate;
        this.player = GameObject.FindWithTag("Player")?.GetComponent<Entity>();
        this.foot = player.GetComponent<Entity>().transform.Find("Foot");
        this.hand = player.GetComponent<Entity>().transform.Find("Hand");
        this.worldItem.EventUnEquip += this.UnEquip;
        Debug.Log("[i] New skateboard created");
    }

    protected override void OnUpdate()
    {
        if (GlobalVariables.Instance.CurrentCamera) 
            Movement();
    }

    public void UnEquip()
    {
        if (GlobalVariables.Instance.CurrentCamera)
        {
            this.worldItem.transform.Rotate(0f, -90f, 0f);
            GlobalVariables.Instance.CurrentCamera = GlobalVariables.Instance.CurrentCamera;
            GlobalVariables.Instance.SkateboardUsed = false;
        }
        Debug.Log("[i] Skateboard unequiped");
    }

    private void Movement()
    {
        if (moving)
        {
            if (vector2.y > 0)
            {
                GlobalVariables.Instance.CurrentSpeed += default_acceleration * Time.deltaTime;
            }
            else if (vector2.y < 0)
            {
                GlobalVariables.Instance.CurrentSpeed -= default_acceleration * Time.deltaTime;
            }
            else if (vector2.y == 0)
            {
                GlobalVariables.Instance.CurrentSpeed -= 2f * Time.deltaTime;
            }
            GlobalVariables.Instance.CurrentSpeed = Math.Clamp(GlobalVariables.Instance.CurrentSpeed, 0, this.max_speed);
        }
        else if (vector2.y == 0)
        {
            GlobalVariables.Instance.CurrentSpeed -= 2f * Time.deltaTime;
        }
        GlobalVariables.Instance.CurrentSpeed = Math.Clamp(GlobalVariables.Instance.CurrentSpeed, 0, this.max_speed);

    }

    public void PlayerInputsUseCases()
    {
        InputHandler.Player.Attack.performed += _ => { if (worldItem.IsEquipped) Use(); };
        InputHandler.Player.Move.performed += _ => { if (GlobalVariables.Instance.CurrentCamera) vector2 = _.ReadValue<Vector2>(); moving = true; };
        InputHandler.Player.Move.canceled += _ => { if (GlobalVariables.Instance.CurrentCamera) vector2.y = 0; vector2.x = 0; moving = false; };
        Debug.Log("[i] Skateboard inputs initiated");
    }

    public void Use()
    {
        GlobalVariables.Instance.SkateboardUsed = !GlobalVariables.Instance.SkateboardUsed;
        if (GlobalVariables.Instance.SkateboardUsed)
        {
            worldItem.Equip(foot);
            worldItem.transform.Rotate(0f, 90f, 0f);
            GlobalVariables.Instance.CurrentSpeed = GlobalVariables.Instance.DefaultSpeedPlayer;
            Debug.Log("[i] Skateboard using");
        }
        else
        {
            worldItem.transform.Rotate(0f, -90f, 0f);
            worldItem.Equip(hand);
            GlobalVariables.Instance.CurrentSpeed = GlobalVariables.Instance.DefaultSpeedPlayer;
            Debug.Log("[i] Skateboard unusing");
        }
    }
}
