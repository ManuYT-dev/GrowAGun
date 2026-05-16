using System;
using System.Linq;
using System.Xml.Schema;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using static UnityEngine.Rendering.VolumeComponent;

public class Inventory: MonoBehaviour
{
    [SerializeField] public int HotbarSlots = 10;
    [SerializeField] public int ItemSlots = 30;
    [SerializeField] public bool CreateInventoryLocation = false;
    [SerializeReference] private Item[] Hotbar;
    [SerializeReference] private Item[] MainInventory;
    [SerializeField] private Transform ItemLocation;
    [SerializeField] private Entity entity;
    [SerializeField] private int _currentIDX;
    private int currentIDX
    {
        get
        {
            return _currentIDX;
        }
        set
        {
            if (value > this.Hotbar.Length - 1)
            {
                _currentIDX = 0;
                return;
            }
            else if (value < 0)
            {
                _currentIDX = this.Hotbar.Length - 1;
                return;
            }
            _currentIDX = value;
        }
    }

    private bool Instantiated = false;
    protected void Start()
    {
        if (!this.Instantiated)
        {
            this.Instantiate(this.HotbarSlots, this.ItemSlots, this.CreateInventoryLocation);
        }

        Transform _ = this.transform.Find("Inventory");
        if (_ != null)
        {
            this.ItemLocation = _;
        }
        this.TryGetComponent(out this.entity);

        this.KeyHandler();
    }

    protected void Update()
    {
    }

    public void Instantiate(int HotbarSlots, int ItemSlots, bool CreateInventoryLocation = false)
    {
        this.Hotbar = new Item[HotbarSlots];
        this.MainInventory = new Item[ItemSlots];

        if (CreateInventoryLocation && this.gameObject.transform.Find("Inventory") == null)
        {
            GameObject itemlocation = new("Inventory");
            itemlocation.transform.parent = this.gameObject.transform;
            this.ItemLocation = itemlocation.transform;
        }

        this.Instantiated = true;
    }

    public void AddItem(Item newItem)
    {
        for (int i = 0; i < this.Hotbar.Length; i++)
        {
            if (this.Hotbar[i] == null)
            {
                if (this.ItemLocation != null)
                    newItem.worldItem.transform.parent = this.ItemLocation;
                this.Hotbar[i] = newItem;
                newItem.worldItem.UnEquip();
                break;
            }
        }
    }

    public void SwapItems(int hotbarSlot, int mainInvSlot)
    {
        if (hotbarSlot < 0 || hotbarSlot >= this.Hotbar.Length || mainInvSlot < 0 || hotbarSlot >= this.MainInventory.Length)
        {
            Debug.LogWarning("Swap error");
            return;
        }

        if (this.currentIDX == hotbarSlot)
        {
            this.UnEquip();
        }

        // https://tearth.dev/posts/performance-of-the-different-ways-to-swap-two-values/ und Unity Array.TrySwap funktion
        (this.Hotbar[hotbarSlot], this.MainInventory[mainInvSlot]) = (this.MainInventory[mainInvSlot], this.Hotbar[hotbarSlot]);
    }

    public void EquipCurrentIDX()
    {
        if (this.TryGetComponent(out Entity entity))
        {
            this.UnEquip();
            if (this.Hotbar[this.currentIDX] == null)
                return;
            entity.HoldItem(this.Hotbar[this.currentIDX].worldItem);
        }
    }

    private void UnEquip()
    {
        WorldItem CurItem = this.entity.CurrentItem;
        if (CurItem != null)
        {
            if (this.ItemLocation != null)
                CurItem.transform.parent = this.ItemLocation;
            else
                CurItem.transform.parent = null;
            this.entity.UnEquipItem();
        }
    }
    private void SelectSlot(InputAction.CallbackContext context)
    {
        // Gemini prompt: Wie kann ich herausfinden ob eine taste gerade gedrückt oder losgelassen wird
        if (!context.ReadValueAsButton())
            return;
        // gemini end

        if (!int.TryParse(context.control.name, out int Slot))
        {
            Debug.LogWarning("Error converting key name to value");
        }
        if (Slot == 0)
            Slot = this.Hotbar.Length;
        this.currentIDX = Slot - 1;
        this.EquipCurrentIDX();
    }

    private void ScrollSlot(InputAction.CallbackContext context)
    {
        float temp = context.ReadValue<float>();
        this.currentIDX += (int)temp;
        this.EquipCurrentIDX();
    }

    private void KeyHandler()
    {
        InputHandler.Player.ScrollSlots.performed += this.ScrollSlot;
        InputHandler.Player.SelectSlot.performed += this.SelectSlot;
        InputHandler.Player.Drop.started += _ =>
        {
            if (this.currentIDX == -1) return;
            this.entity.DropItem();
            this.Hotbar[this.currentIDX] = null;
        };
    }
}
