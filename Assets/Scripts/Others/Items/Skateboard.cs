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

    protected Skateboard() : base() {}
 
    public Skateboard(ItemScriptable itemScriptable) : base(itemScriptable)
    {
        this.Setup();
    }

    public Skateboard(ItemScriptable itemScriptable, WorldItem worldItem) : base(itemScriptable, worldItem)
    {
        this.Setup();
    }

    private void Setup()
    {
        PlayerInputsUseCases();

        this.player = GameObject.FindWithTag("Player")?.GetComponent<Entity>();
        this.foot = player.Foot;
        this.hand = player.Hand;

        this.worldItem.EventUnEquip += Unequip;
        Debug.Log("[i] New skateboard created");
    }

    private void Unequip()
    {
        if (GlobalVariables.Instance.SkateboardUsed)
        {
            this.Use();
            this.worldItem.UnEquip();
        }
    }

    protected override void OnUpdate()
    {
        if (GlobalVariables.Instance.SkateboardUsed)
            this.Movement(); 
    }

    public void UnEquip()
    {
        if (GlobalVariables.Instance.SkateboardUsed)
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
        InputHandler.Player.Move.performed += _ => { if (GlobalVariables.Instance.SkateboardUsed && !GlobalVariables.Instance.InUI) vector2 = _.ReadValue<Vector2>(); moving = true; };
        InputHandler.Player.Move.canceled += _ => { if (GlobalVariables.Instance.SkateboardUsed && !GlobalVariables.Instance.InUI) vector2.y = 0; vector2.x = 0; moving = false; };
        InputHandler.Items.Primary.performed += _ => { if (worldItem.IsEquipped && !GlobalVariables.Instance.InUI) Use(); };
    }

    public void Use()
    {
        GlobalVariables.Instance.SkateboardUsed = !GlobalVariables.Instance.SkateboardUsed;
        if (GlobalVariables.Instance.SkateboardUsed)
        {
            Player.ASP += 4;
            this.player.TakeDamage(4);
            this.worldItem.Equip(foot);
            this.worldItem.transform.Rotate(0f, 90f, 0f);
            GlobalVariables.Instance.CurrentSpeed = GlobalVariables.Instance.DefaultSpeedPlayer;
            Debug.Log("[i] Skateboard using");
        }
        else
        {
            this.worldItem.transform.Rotate(0f, -90f, 0f);
            this.worldItem.Equip(hand);
            GlobalVariables.Instance.CurrentSpeed = GlobalVariables.Instance.DefaultSpeedPlayer;
            Debug.Log("[i] Skateboard unusing");
        }
    }
}
