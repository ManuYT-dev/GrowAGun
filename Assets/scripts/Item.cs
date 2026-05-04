using UnityEngine;
using UnityEngine.InputSystem;


public class Item : Interactable
{
    public bool IsOnGround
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
    public bool IsEquipped = false;
    [SerializeField] bool _IsOnGround = true;

    private Inventory cachedInventory;

    protected override void Start()
    {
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

    public void UnEquip()
    {
        if (this.transform.tag == "Skateboard")
        {
            this.transform.Rotate(0f, -90f, 0f);
            GlobalVariables.CurrentSpeed = GlobalVariables.DefaultSpeedPlayer;
            Debug.Log("Skate Rotated back");
        }
            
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
    }

    public void Hide()
    {
        this.gameObject.SetActive(false);
    }

    public void Show()
    {
        this.gameObject.SetActive(true);
    }
}
