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
                this.ShowText();
            }
            else
            {
                this.HideText();
            }
        }
    }

    [Header("State")]
    [SerializeField] protected bool IsEquipped = false;
    [SerializeField] protected bool _IsOnGround = true;

    public Action EventUpdate;
    public Action<Entity> EventInteract;
    public Action<Transform> EventEquip;
    public Action EventUnEquip;
    public Action EventPickup;
    public Action EventDrop;

    public Item ItemData { get; private set; }

    protected override void Start()
    {
        base.Start();
        string keyboardKey = InputHandler.Player.Interact.GetBindingDisplayString(
        0,
        "Keyboard&Mouse"
        );
        this.InteractionText = $"{keyboardKey} to pickup";
        Initialize(new());
    }

    protected virtual void Update()
    {
        base.Update();

        this.EventUpdate?.Invoke();
    }

    public void Initialize(Item itemData)
    {
        this.ItemData = itemData;
        this.ItemData.Object = this;
    }

    protected override void Interact(Entity interactingEntity)
    {
        this.ItemData.inventory = interactingEntity.gameObject.GetComponent<Inventory>();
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
        if (this.ItemData.inventory != null)
        {
            this.ItemData.inventory.AddItem(this.ItemData);
            this.UnEquip(); // Nur Item in das Inventar reinlegen und nicht Equipen
        }

        this.EventPickup?.Invoke();
    }

    public void Drop()
    {
        this.IsOnGround = true;
        this.IsEquipped = false;
        this.gameObject.transform.parent = null;
        this.ItemData.inventory = null;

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
