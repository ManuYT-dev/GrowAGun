using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Inventory: MonoBehaviour
{
    [Header("Inventory Settings")]
    [SerializeField] public int HotbarSlots = 10;
    [SerializeField] public int ItemSlots = 30;
    [SerializeField] public bool CreateInventoryLocation = false;

    [Header("UI Generation")]
    public GameObject SlotPrefab;
    public Transform HotbarUIParent;
    public Transform MainInvUIParent;
    public GameObject DraggableItemPrefab;

    [HideInInspector] public DropItem[] HotbarUISlots;
    [HideInInspector] public DropItem[] MainInvUISlots;

    [Header("Backend Data")]
    [SerializeReference] public Item[] Hotbar; // DEBUG CHANGE TO PRIVATE LATER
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
            throw new Exception("INITIALIZE INVENTORY!!!");
        }

        Transform _ = this.transform.Find("Inventory");
        if (_ != null)
        {
            this.ItemLocation = _;
        }
        this.TryGetComponent(out this.entity);

        this.KeyHandler();
        Debug.Log("[i] Inventory initialized");
    }

    protected void Update()
    {
    }

    public void Instantiate(int HotbarSlots, int ItemSlots, GameObject slotPrefab, Transform hotbarParent, Transform mainInvParent, GameObject itemPrefab, bool CreateInventoryLocation = false)
    {
        this.SlotPrefab = slotPrefab;
        this.HotbarUIParent = hotbarParent;
        this.MainInvUIParent = mainInvParent;
        this.DraggableItemPrefab = itemPrefab;

        this.Hotbar = new Item[HotbarSlots];
        this.MainInventory = new Item[ItemSlots];
        this.HotbarUISlots = new DropItem[HotbarSlots];
        this.MainInvUISlots = new DropItem[ItemSlots];

        if (CreateInventoryLocation && this.gameObject.transform.Find("Inventory") == null)
        {
            GameObject itemlocation = new("Inventory");
            itemlocation.transform.parent = this.gameObject.transform;
            this.ItemLocation = itemlocation.transform;
        }

        this.GenerateUI();
        this.Instantiated = true;
        Debug.Log("[i] Inventory instantiated");
    }

    // Gemini prompt: How can i procedurally generate my inventory
    private void GenerateUI()
    {
        if (this.SlotPrefab == null)
        {
            Debug.LogWarning("Slot Prefab is missing! Cannot generate UI.");
            return;
        }

        if (this.HotbarUIParent != null)
        {
            for (int i = 0; i < this.HotbarSlots; i++)
            {
                GameObject newSlot = Instantiate(this.SlotPrefab, this.HotbarUIParent);
                newSlot.name = $"HotbarSlot_{i}";

                DropItem slotScript = newSlot.GetComponent<DropItem>();
                slotScript.slotIndex = i;
                slotScript.isHotbar = true;
                slotScript.inventoryBackend = this;

                this.HotbarUISlots[i] = slotScript;
            }
            Debug.Log("[i] Generated Hotbar");
        }
        else
        {
            Debug.LogWarning("[w] Warning no hotbar ui selected");
        }

        if (this.MainInvUIParent != null)
        {
            for (int i = 0; i < this.ItemSlots; i++)
            {
                GameObject newSlot = Instantiate(this.SlotPrefab, this.MainInvUIParent);
                newSlot.name = $"MainInvSlot_{i}";

                DropItem slotScript = newSlot.GetComponent<DropItem>();
                slotScript.slotIndex = i;
                slotScript.isHotbar = false;
                slotScript.inventoryBackend = this;

                this.MainInvUISlots[i] = slotScript;
            }
            Debug.Log("[i] Generated MainInv");
        }
        else
        {
            Debug.LogWarning("[w] Warning no MainInv ui selected");
        }
    }

    public void MoveOrSwapItem(DropItem sourceUI, DropItem targetUI)
    {
        this.SwapItems(sourceUI.isHotbar, sourceUI.slotIndex, targetUI.isHotbar, targetUI.slotIndex);
    }

    // Gemini end

    public void AddItem(Item newItem)
    {
        if (newItem == null)
        {
            Debug.LogWarning("[w] Null was tried to add to the inventory");
            return;
        }

        for (int i = 0; i < this.Hotbar.Length; i++)
        {
            if (this.Hotbar[i] == null)
            {
                if (this.ItemLocation != null && newItem.worldItem != null)
                    newItem.worldItem.transform.parent = this.ItemLocation;

                if (newItem.worldItem != null)
                    newItem.worldItem.UnEquip();

                this.Hotbar[i] = newItem;

                if (this.DraggableItemPrefab != null && this.HotbarUISlots[i] != null)
                {
                    GameObject uiItem = Instantiate(this.DraggableItemPrefab, this.HotbarUISlots[i].transform);
                    if (uiItem.TryGetComponent(out DraggableItem dragScript))
                    {
                        dragScript.image.sprite = newItem.ItemIcon;
                    }
                }

                if (this.currentIDX == i)
                    this.EquipCurrentIDX();
                break;
            }
        }

        Debug.Log("[i] Item added to inventory");
    }

    public void SwapItems(bool IsHotbar1, int Slot1, bool IsHotbar2, int Slot2)
    {
        if (Slot1 < 0 || Slot2 < 0) return;

        // Prompt: How can i do python x = 10 if t <= 9 else 20 in c#
        // Answer: int x = t <= 9 ? 10 : 20;

        Item Slot1Item = IsHotbar1 ? this.Hotbar[Slot1] : this.MainInventory[Slot1];
        Item Slot2Item = IsHotbar2 ? this.Hotbar[Slot2] : this.MainInventory[Slot2];

        if (IsHotbar1)
            this.Hotbar[Slot1] = Slot2Item;
        else
            this.MainInventory[Slot1] = Slot2Item;

        if (IsHotbar2)
            this.Hotbar[Slot2] = Slot1Item;
        else
            this.MainInventory[Slot2] = Slot1Item;
        
        if ((IsHotbar1 && this.currentIDX == Slot1) || (IsHotbar2 && this.currentIDX == Slot2))
            this.EquipCurrentIDX();
        Debug.Log("[i] Swapped items");
    }

    public void EquipCurrentIDX()
    {
        if (this.TryGetComponent(out Entity entity))
        {
            this.UnEquip();
            if (this.Hotbar[this.currentIDX] == null)
                return;
            entity.HoldItem(this.Hotbar[this.currentIDX].worldItem);
            Debug.Log("[i] Equiped current item");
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
            Debug.Log("[i] Unequiping Item");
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
        Debug.Log("[i] Selecting slot");
    }

    private void ScrollSlot(InputAction.CallbackContext context)
    {
        float temp = context.ReadValue<float>();
        this.currentIDX += (int)temp;
        this.EquipCurrentIDX();
        Debug.Log("[i] Scrolling slot");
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
        Debug.Log("[i] Keyhandler initialized");
    }
}
