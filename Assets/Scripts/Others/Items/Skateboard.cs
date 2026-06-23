using System;
using UnityEngine;
using UnityEngine.InputSystem;

[System.Serializable]
public class Skateboard: Item
{
    #region Variables
    [SerializeField] private float defaultAcceleration = 3f;
    [SerializeField] private float maxSpeed = 17f;
    private bool moving;
    private Entity player;
    private Vector2 vector2;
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
    #endregion

    #region Overrides
    public override void Load(ItemScriptable baseData, WorldItem targetWorldItem = null)
    {
        base.Load(baseData, targetWorldItem);

        this.Setup();
    }

    protected override void OnUpdate()
    {
        if (GlobalVariables.Instance.SkateboardUsed)
            this.Movement(); 
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();

        InputHandler.Player.Move.performed -= this.Moving;
        InputHandler.Player.Move.canceled -= this.Moving;
        InputHandler.Items.Primary.performed -= this.LeftClick;
    }
    #endregion

    public void UnEquip()
    {
        if (GlobalVariables.Instance.SkateboardUsed)
        {
            this.worldItem.transform.localRotation = Quaternion.identity;
            GlobalVariables.Instance.CurrentCamera = GlobalVariables.Instance.CurrentCamera;
            GlobalVariables.Instance.SkateboardUsed = false;
        }
        Debug.Log("[i] Skateboard unequiped");
    }

    private void Movement()
    {
        if (this.moving)
        {
            if (this.vector2.y > 0)
            {
                GlobalVariables.Instance.CurrentSpeed += defaultAcceleration * Time.deltaTime;
            }
            else if (this.vector2.y < 0)
            {
                GlobalVariables.Instance.CurrentSpeed -= defaultAcceleration * Time.deltaTime;
            }
            else if (this.vector2.y == 0)
            {
                GlobalVariables.Instance.CurrentSpeed -= 2f * Time.deltaTime;
            }
            GlobalVariables.Instance.CurrentSpeed = Math.Clamp(GlobalVariables.Instance.CurrentSpeed, 0, this.maxSpeed);
        }
        else if (this.vector2.y == 0)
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
            this.worldItem.Equip(this.foot);
            this.worldItem.transform.localRotation = Quaternion.identity;

            GlobalVariables.Instance.CurrentSpeed = GlobalVariables.Instance.DefaultSpeedPlayer;
            Debug.Log("[i] Skateboard using");
        }
        else
        {
            this.worldItem.transform.localRotation = Quaternion.identity;
            this.worldItem.Equip(this.hand);

            GlobalVariables.Instance.CurrentSpeed = GlobalVariables.Instance.DefaultSpeedPlayer;
            Debug.Log("[i] Skateboard unusing");
        }
    }

    private void Moving(InputAction.CallbackContext callbackContext)
    {
        if (GlobalVariables.Instance.SkateboardUsed && callbackContext.performed && !GlobalVariables.Instance.InUI)
        {
            this.vector2 = callbackContext.ReadValue<Vector2>();
            this.moving = true;
        }

        if (GlobalVariables.Instance.SkateboardUsed && callbackContext.canceled && !GlobalVariables.Instance.InUI)
        {
            this.vector2.y = 0;
            this.vector2.x = 0;
            this.moving = false;
        }
    }

    private void LeftClick(InputAction.CallbackContext callbackContext)
    {
        if (this.worldItem.IsEquipped && !GlobalVariables.Instance.InUI)
            this.Use();
    }
    #endregion
}
