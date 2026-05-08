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
    protected bool IsEquipped = false;
    [SerializeField] protected bool _IsOnGround = true;

    private Inventory cachedInventory;

    protected override void Start()
    {
        base.Start();
        string keyboardKey = InputHandler.Player.Interact.GetBindingDisplayString(
        0,
        "Keyboard&Mouse"
        );
        this.InteractionText = $"{keyboardKey} to pickup";
    }

    protected override void Interact(Entity interacting_entity)
    {
        this.cachedInventory = interacting_entity.gameObject.GetComponent<Inventory>();
        this.Pickup();
    }

    public void Equip(Transform hand)
    {
        // Hand ist der Ort wo das Item sein soll/gehalten werden soll.
        this.transform.parent = hand;
        this.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
        this.IsEquipped = true;
        this.IsOnGround = false;
        this.Show();
    }

    public virtual void UnEquip()
    {      
        this.IsEquipped = false;
        this.IsOnGround = false;
        this.Hide();
    }

    public void Pickup()
    {
        if (!IsOnGround) return;

        if (cachedInventory != null)
        {
            cachedInventory.AddItem(this);
            this.UnEquip(); // Nur Item in das Inventar reinlegen und nicht Equipen
        }
    }

    public void Drop()
    {
        this.IsOnGround = true;
        this.IsEquipped = false;
        this.gameObject.transform.parent = null;
        this.cachedInventory = null;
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
