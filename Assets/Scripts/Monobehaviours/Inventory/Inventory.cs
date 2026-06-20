using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Inventory: BaseBehaviour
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
    [SerializeReference] private Item[] _hotbar;
    [SerializeReference] private Item[] _mainInventory;
    [SerializeField] private Transform ItemLocation;
    [SerializeField] private int _currentIDX;

    // Property
    public Item[] Hotbar
    {
        get => _hotbar;
        private set => _hotbar = value;
    }

    public Item[] MainInventory
    {
        get => _mainInventory;
        private set => _mainInventory = value;
    }

    public int currentIDX
    {
        get
        {
            return _currentIDX;
        }
        set
        {   
            _currentIDX = Mathf.Clamp(value, 0, this.Hotbar.Length - 1);
            this.EquipCurrentIDX();
        }
    }

    public Entity Owner { get; private set; }
    private bool Instantiated = false;

    #region DefaultFunctions
    protected void Awake()
    {
        Transform _ = this.transform.Find("Inventory");
        if (_ != null)
        {
            this.ItemLocation = _;
        }

        this.TryGetComponent(out Entity entity);
        this.Owner = entity;
    }

    protected void Start()
    {
        if (!this.Instantiated)
        {
            throw new Exception("INITIALIZE INVENTORY!!!");
        }

        this.KeyHandler();
        Debug.Log("[i] Inventory initialized");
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
    #endregion

    #region ItemAdding
    public void AddItem(Item newItem)
    {
        if (newItem == null)
            return;

        if (newItem.IsStackable)
        {
            int leftover = this.TryStackItem(newItem);

            if (leftover <= 0)
            {
                if (newItem.worldItem != null)
                {
                    Destroy(newItem.worldItem.gameObject);
                }
                Debug.Log("[i] Item fully stacked into existing slots");
                return;
            }

            newItem.SetAmount(leftover);
        }

        // Gemini prompt: How can i get the index of the first empty slot in a array
        int hotbarIdx = Array.IndexOf(this.Hotbar, null);
        int mainInvIdx = (hotbarIdx == -1) ? Array.IndexOf(this.MainInventory, null) : -1;
        // gemini end

        if (hotbarIdx == -1 && mainInvIdx == -1)
        {
            Debug.LogWarning("[w] Inventory is completely full!");
            newItem?.worldItem?.transform?.SetParent(null);
            return;
        }

        if (hotbarIdx != -1)
        {
            this.TryAddHotbar(newItem, hotbarIdx);
        }
        else
        {
            this.TryAddMainInv(newItem, mainInvIdx);
        }
        
        Debug.Log("[i] Item added to inventory");
    }

    public bool TryAddHotbar(Item newItem, int slotIDX, bool dontEquip = false)
    {
        try
        {
            if (newItem == null)
            {
                Debug.LogWarning("[w] Null was tried to add to the inventory");
                return false;
            }

            if (this.Hotbar[slotIDX] != null)
                throw new Exception("Error: Slot is not empty");

            if (newItem.ItemInventory == null)
                newItem.ItemInventory = this;

            this.SetItemLocation(newItem);

            this.Hotbar[slotIDX] = newItem;

            if (this.currentIDX == slotIDX && !dontEquip)
                this.EquipCurrentIDX();

            if (this.HotbarUISlots[slotIDX] != null)
            {
                SpawnItemUI(this.HotbarUISlots[slotIDX].transform, newItem);
            }
            return true;
        }
        catch (Exception e)
        {
            Debug.LogError($"[e] Error selecting slot {e}");
            return false;
        }
    }

    public bool TryAddMainInv(Item newItem, int slotIDX)
    {
        try
        {
            if (newItem == null)
            {
                Debug.LogWarning("[w] Null was tried to add to the inventory");
                return false;
            }

            if (this.MainInventory[slotIDX] != null)
                throw new Exception("Error: Slot is not empty");

            if (newItem.ItemInventory == null)
                newItem.ItemInventory = this;

            this.SetItemLocation(newItem);

            this.MainInventory[slotIDX] = newItem;

            if (this.MainInvUISlots[slotIDX] != null)
            {
                SpawnItemUI(this.MainInvUISlots[slotIDX].transform, newItem);
            }
            return true;
        }
        catch
        {
            Debug.LogError("[e] Selected slot is out of bounds");
            return false;
        }
    }

    public bool TryAddItemAt(Item item, bool isHotbar, int slotIndex)
    {
        if (isHotbar)
        {
            return this.TryAddHotbar(item, slotIndex, true);
        }
        else
        {
            return this.TryAddMainInv(item, slotIndex);
        }
    }
    private int TryStackItem(Item newItem)
    {
        int amountLeft = newItem.Amount;

        for (int i = 0; i < this.Hotbar.Length; i++)
        {
            Item slot = this.Hotbar[i];
            if (slot != null && slot.ScriptableID == newItem.ScriptableID)
            {
                amountLeft = slot.AddAmount(amountLeft);

                if (amountLeft <= 0)
                    return 0;
            }
        }

        for (int i = 0; i < this.MainInventory.Length; i++)
        {
            Item slot = this.MainInventory[i];
            if (slot != null && slot.ScriptableID == newItem.ScriptableID)
            {
                amountLeft = slot.AddAmount(amountLeft);

                if (amountLeft <= 0)
                    return 0;
            }
        }

        return amountLeft;
    }
    #endregion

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
            this.UnEquipCurrentIDX();
            if (this.Hotbar[this.currentIDX] == null)
                return;

            entity.HoldItem(this.Hotbar[this.currentIDX].worldItem);
            Debug.Log("[i] Equiped current item");
        }
    }

    public void UnEquipCurrentIDX()
    {
        WorldItem CurItem = this.Owner.CurrentItem;
        if (CurItem != null)
        {
            if (this.ItemLocation != null)
                CurItem.transform.parent = this.ItemLocation;
            else
                CurItem.transform.parent = null;
            this.Owner.UnEquipItem();
            Debug.Log("[i] Unequiping Item");
        }
    }

    public void DropCurrentItem()
    {
        if (this.currentIDX == -1)
            return;

        this.Owner.DropItem();
        this.Hotbar[this.currentIDX] = null;

        foreach (Transform child in this.HotbarUISlots[this.currentIDX].transform)
        {
            Destroy(child.gameObject);
        }
    }

    public void MoveOrSwapItem(DropItem sourceUI, DropItem targetUI)
    {
        this.SwapItems(sourceUI.isHotbar, sourceUI.slotIndex, targetUI.isHotbar, targetUI.slotIndex);
    }

    // Remove and Drop the item from a Slot optionally also destroy its worldItem
    // Returns true if slot is empty otherwise false
    public bool RemoveItemFromSlot(bool isHotbar, int slotIndex, bool destroyItem = false, bool hideItem = true)
    {
        Item targetItem = isHotbar ? this.Hotbar[slotIndex] : this.MainInventory[slotIndex];

        if (targetItem == null)
            return true;

        bool isEmpty = targetItem.RemoveAmount(1);

        if (isEmpty)
        {
            if (isHotbar)
            {
                if (this.currentIDX == slotIndex)
                {
                    this.Owner.UnEquipItem();
                }
                this.Hotbar[slotIndex] = null;
            }
            else
            {
                this.MainInventory[slotIndex] = null;
            }

            DropItem uiSlot = isHotbar ? this.HotbarUISlots[slotIndex] : this.MainInvUISlots[slotIndex];
            if (uiSlot != null)
            {
                foreach (Transform child in uiSlot.transform)
                {
                    Destroy(child.gameObject);
                }
            }

            if (targetItem.worldItem != null)
            {
                targetItem.worldItem.gameObject.SetActive(!hideItem);
            }

            if (destroyItem)
            {
                if (targetItem.worldItem != null)
                {
                    targetItem.Delete();
                }
            }

            Debug.Log($"[i] Removed item from {(isHotbar ? "Hotbar" : "MainInv")} slot {slotIndex}");
        }
        else
        {
            Debug.Log($"[i] Reduced item amount in {(isHotbar ? "Hotbar" : "MainInv")} slot {slotIndex}. Remaining: {targetItem.Amount}");
        }

        return isEmpty;
    }

    #region Privates
    private void SpawnItemUI(Transform slotParent, Item item)
    {
        if (this.DraggableItemPrefab == null) return;

        GameObject uiItem = Instantiate(this.DraggableItemPrefab, slotParent);
        if (uiItem.TryGetComponent(out DraggableItem dragScript))
        {
            dragScript.image.sprite = item.ItemIcon;
            dragScript.itemReference = item;

            item.UIDraggableItem = dragScript;
            item.UpdateUIText();
        }
    }

    private void SetItemLocation(Item newItem)
    {
        if (newItem.worldItem != null)
        {
            if (this.ItemLocation != null)
                newItem.worldItem.transform.parent = this.ItemLocation;

            newItem.worldItem.UnEquip();
        }
    }
    private void SelectSlot(InputAction.CallbackContext context)
    {
        // Gemini prompt: Wie kann ich herausfinden ob eine taste gerade gedr�ckt oder losgelassen wird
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
        Debug.Log("[i] Selecting slot");
    }

    private void ScrollSlot(InputAction.CallbackContext context)
    {
        float temp = context.ReadValue<float>();
        this.currentIDX += (int)temp;
        Debug.Log("[i] Scrolling slot");
    }

    private void KeyHandler()
    {
        InputHandler.Inventory.ScrollSlots.performed += this.ScrollSlot;
        InputHandler.Inventory.SelectSlot.performed += this.SelectSlot;
        InputHandler.Items.Drop.started += _ => this.DropCurrentItem();
        Debug.Log("[i] Keyhandler initialized");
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
    // Gemini end
    #endregion
}
