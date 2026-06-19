using System;
using UnityEngine;
using UnityEngine.InputSystem;

[System.Serializable]
public class Skateboard: Item
{
    #region Variables
    [SerializeField] private float defaultAcceleration = 6f;
    [SerializeField] private float maxSpeed = 25f;

    private bool moving;
    private Vector2 vector2;
    private Entity player;
    private Transform foot;
    private Transform hand;
    #endregion

    #region Inits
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
        this.PlayerInputsUseCases();

        this.player = GameObject.FindWithTag("Player")?.GetComponent<Entity>();
        this.foot = player.Foot;
        this.hand = player.Hand;
        Debug.Log("[i] New skateboard created");
    }
    #endregion

    public override void Load(ItemScriptable baseData, WorldItem targetWorldItem = null)
    {
        base.Load(baseData, targetWorldItem);

        this.Setup();
    }

    protected override void OnUpdate()
    {
        if (GlobalVariables.Instance.SkateboardUsed)      
            Movement(); 
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();

        InputHandler.Player.Move.performed -= this.Moving;
        InputHandler.Player.Move.canceled -= this.Moving;
        InputHandler.Items.Primary.performed -= this.LeftClick;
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
                GlobalVariables.Instance.CurrentSpeed += defaultAcceleration * Time.deltaTime;
            }
            else if (vector2.y < 0)
            {
                GlobalVariables.Instance.CurrentSpeed -= defaultAcceleration * Time.deltaTime;
            }
            else if (vector2.y == 0)
            {
                GlobalVariables.Instance.CurrentSpeed -= 2f * Time.deltaTime;
            }
            GlobalVariables.Instance.CurrentSpeed = Math.Clamp(GlobalVariables.Instance.CurrentSpeed, 0, this.maxSpeed);
        }
        else if (vector2.y == 0)
        {
            GlobalVariables.Instance.CurrentSpeed -= 2f * Time.deltaTime;
        }
        GlobalVariables.Instance.CurrentSpeed = Math.Clamp(GlobalVariables.Instance.CurrentSpeed, 0, this.maxSpeed);
    }

    #region Inputs
    public void PlayerInputsUseCases()
    {
        InputHandler.Player.Move.performed += this.Moving;
        InputHandler.Player.Move.canceled += this.Moving;
        InputHandler.Items.Primary.performed += this.LeftClick;
    }

    private void Use()
    {
        GlobalVariables.Instance.SkateboardUsed = !GlobalVariables.Instance.SkateboardUsed;
        if (GlobalVariables.Instance.SkateboardUsed)
        {
            if (this.player is Player player)
            {
                player.ASP += 4;
            }

            this.player.TakeDamage(4);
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

    private void Moving(InputAction.CallbackContext callbackContext)
    {
        if (GlobalVariables.Instance.SkateboardUsed && callbackContext.performed)
        {
            this.vector2 = callbackContext.ReadValue<Vector2>();
            moving = true;
        }

        if (GlobalVariables.Instance.SkateboardUsed && callbackContext.canceled)
        {
            this.vector2.y = 0;
            this.vector2.x = 0;
            this.moving = false;
        }
    }

    private void LeftClick(InputAction.CallbackContext callbackContext)
    {
        if (this.worldItem.IsEquipped)
            this.Use();
    }
    #endregion
}
