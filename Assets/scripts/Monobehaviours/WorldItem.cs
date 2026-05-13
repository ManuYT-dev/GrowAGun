using System;
using UnityEngine;
using UnityEngine.InputSystem;

// Source - https://stackoverflow.com/a/64749403
// Posted by Kinin Roza, modified by community. See post 'Timeline' for change history
// Retrieved 2026-05-11, License - CC BY-SA 4.0

namespace System.Runtime.CompilerServices
{
    internal static class IsExternalInit { }
}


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
                this.ShowText();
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
        init { _itemID = value; }
    }

    protected override void Start()
    {
        base.Start();
        string keyboardKey = InputHandler.Player.Interact.GetBindingDisplayString(
        0,
        "Keyboard&Mouse"
        );
        this.InteractionText = $"{keyboardKey} to pickup";

        if (this.ItemData == null)
        {
            if (this.ItemID == itemIDs.Null) throw new Exception("No Item or ItemID defined");

            if (IDToScriptable.TryGetObject(this.ItemID, out ItemScriptable itemScriptable))
                this.ItemData = new(itemScriptable, this);
        }
    }

    protected override void Update()
    {
        base.Update();
        this.EventUpdate?.Invoke();
    }

    public void Initialize(Item itemData)
    {
        this.ItemData = itemData;
        this.ItemData.worldItem = this;
    }

    protected override void Interact(Entity interactingEntity)
    {
        this.ItemData.ItemInventory = interactingEntity.gameObject.GetComponent<Inventory>();
        this.Pickup();

        this.EventInteract?.Invoke(interactingEntity);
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
    }

    public virtual void UnEquip()
    {      
        this.IsEquipped = false;
        this.IsOnGround = false;
        this.Hide();

        this.EventUnEquip?.Invoke();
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
    }

    public void Drop()
    {
        this.IsOnGround = true;
        this.IsEquipped = false;
        this.gameObject.transform.parent = null;
        this.ItemData.ItemInventory = null;

        this.EventDrop?.Invoke();
    }

    protected void Hide()
    {
        this.gameObject.SetActive(false);
    }

    protected void Show()
    {
        this.gameObject.SetActive(true);
    }
}
