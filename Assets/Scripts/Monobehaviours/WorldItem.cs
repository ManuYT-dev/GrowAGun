using System;
using UnityEngine;
using UnityEngine.InputSystem;



public class WorldItem : Interactable
{
    protected bool IsOnGround
    {
        get
        {
            return _IsOnGround;
        }
        set
        {
            _IsOnGround = value;
            if (value)
            {
                this.ShowText(this.itemOwner);
            }
            else
            {
                this.HideText();
            }
        }
    }

    [Header("State")]
    public bool IsEquipped { get; private set; } = false;
    [SerializeField] protected bool _IsOnGround = true;
    [SerializeField] private itemIDs _itemID;

    public Action EventUpdate;
    public Action<Entity> EventInteract;
    public Action<Transform> EventEquip;
    public Action EventUnEquip;
    public Action EventPickup;
    public Action EventDrop;

    [SerializeReference] private Item _itemData;
    public Item ItemData
    {
        get { return _itemData; }
        private set { _itemData = value; }
    }
    public itemIDs ItemID
    {
        get { return _itemID; }
        private set { _itemID = value; }
    }
    public ScriptableObject? ObjectSpecificScriptable;
    [SerializeField] private Entity itemOwner;

    protected override void Start()
    {
        base.Start();
        // Gemini start: how can i get the key that needs to be pressed to interact with items
        string keyboardKey = InputHandler.Player.Interact.GetBindingDisplayString(
        0,
        "Keyboard&Mouse"
        );
        this.InteractionText = $"{keyboardKey} to pickup";
        // Gemini end

        if (this.ItemData == null)
        {
            if (this.ItemID == itemIDs.Null)
                throw new Exception("No Item or ItemID defined");
            this.ItemData = IDToClass.CreateItem(this.ItemID, this);
        }
        Debug.Log("[i] WorldItem started");
    }

    protected override void Update()
    {
        base.Update();
        this.EventUpdate?.Invoke();
    }

    public void Load(WorldItemSerialize worldItemSerialize)
    {
        this.ItemID = worldItemSerialize.ItemID;
        this.ObjectSpecificScriptable = worldItemSerialize.ObjectSpecificScriptable;

        this.transform.SetPositionAndRotation(
            worldItemSerialize.Positon.ToVector3(),
            worldItemSerialize.Rotation.ToQuaternion()
            );
        Debug.Log("[i] WorldItem loaded");
    }

    public void Initialize(Item itemData)
    {
        this.ItemData = itemData;
        this.ItemData.worldItem = this;
        Debug.Log("[i] WorldItem initialized");
    }

    protected override void Interact(Entity interactingEntity)
    {
        this.itemOwner = interactingEntity;
        this.ItemData.ItemInventory = interactingEntity.gameObject.GetComponent<Inventory>();
        this.Pickup();

        this.EventInteract?.Invoke(interactingEntity);
        Debug.Log("[i] WorldItem interacted");
    }

    public void Equip(Transform hand)
    {
        // Hand ist der Ort wo das Item sein soll/gehalten werden soll.
        this.transform.parent = hand;
        this.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
        this.IsEquipped = true;
        this.IsOnGround = false;
        this.Show();

        this.EventEquip?.Invoke(hand);
        Debug.Log("[i] WorldItem equiped");
    }

    public virtual void UnEquip()
    {      
        this.IsEquipped = false;
        this.IsOnGround = false;
        this.Hide();

        this.EventUnEquip?.Invoke();
        Debug.Log("[i] WorldItem unequiped");
    }

    public void Pickup()
    {
        if (!IsOnGround) return;
        if (this.ItemData.ItemInventory != null)
        {
            this.ItemData.ItemInventory.AddItem(this.ItemData);
            this.UnEquip(); // Nur Item in das Inventar reinlegen und nicht Equipen
        }

        this.EventPickup?.Invoke();
        Debug.Log("[i] WorldItem picked up");
    }

    public void Drop()
    {
        this.itemOwner = null;
        this.IsOnGround = true;
        this.IsEquipped = false;
        this.gameObject.transform.parent = null;
        this.ItemData.ItemInventory = null;

        this.EventDrop?.Invoke();
        Debug.Log("[i] WorldItem droped");
    }

    protected void Hide()
    {
        Debug.Log("[i] WorldItem hidden");
        this.gameObject.SetActive(false);
    }

    protected void Show()
    {
        Debug.Log("[i] WorldItem enabled");
        this.gameObject.SetActive(true);
    }

    public override void ShowText(Entity entity)
    {
        if (!this.IsOnGround) return;
        base.ShowText(entity);
    }
}
