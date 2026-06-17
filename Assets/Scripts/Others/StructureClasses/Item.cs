using UnityEngine;
using Newtonsoft.Json;

[System.Serializable]
public class Item
{
    [Header("Item Settings")]
    public scriptableID ScriptableID;
    public string ItemName;

    public int MaxStackSize;
    public int Price;
    public bool CanBeDropped;
    public bool IsStackable;
    public int Amount
    {
        get => _amount;
        private set
        {
            _amount = value;
            this.UpdateUIText();
        }
    }

    [JsonIgnore] public Sprite ItemIcon;
    [JsonIgnore] public GameObject ItemPrefab;
    [JsonIgnore] public Inventory ItemInventory;
    [JsonIgnore] public WorldItem worldItem;
    [JsonIgnore] public DraggableItem UIDraggableItem;

    private int _amount = 1;

    private bool isProperlyInitialized;

    #region Inits
    protected Item()
    {
    }

    public Item(ItemScriptable itemScriptable)
    {
        this.Initialize(itemScriptable);
        this.CreateWorldObject();

        Debug.Log("[i] New item created");
    }

    public Item(ItemScriptable itemScriptable, WorldItem worldItem)
    {
        this.worldItem = worldItem;
        this.Initialize(itemScriptable);

        Debug.Log("[i] New item created");
    }

    public void Initialize(ItemScriptable itemScriptable)
    {
        this.isProperlyInitialized = true;
        this.SetValues(itemScriptable);

        if (this.worldItem != null)
        {
            this.worldItem.EventUpdate += this.OnUpdate;
            this.worldItem.EventDestroy += this.OnDestroy;
        }
    }

    public void CreateWorldObject()
    {
        if (!this.isProperlyInitialized)
        {
            throw new System.Exception("CRITICAL: A child class forgot to call base(ItemScriptable)!");
        }

        if (this.ItemPrefab != null)
        {
            this.ItemPrefab = Object.Instantiate(ItemPrefab);
            if (!this.ItemPrefab.TryGetComponent(out this.worldItem))
            {
                throw new System.Exception("Object doesn�t have WorldItem component");
            }
            this.worldItem.Initialize(this);
            Debug.Log("[i] New Object created");
        }
        else
        {
            Debug.LogError("[E]: The provided ItemScriptable has no Item prefab");
        }
    }

    private void SetValues(ItemScriptable itemScriptable)
    {
        if (!this.isProperlyInitialized)
        {
            throw new System.Exception("CRITICAL: A child class forgot to call base(ItemScriptable)!");
        }

        this.ScriptableID = itemScriptable.ScriptableID;
        this.ItemName = itemScriptable.itemName;
        this.ItemIcon = itemScriptable.itemIcon;
        this.ItemPrefab = itemScriptable.itemPrefab;
        this.MaxStackSize = itemScriptable.maxStackSize;
        this.Price = itemScriptable.Price;
        this.IsStackable = itemScriptable.isStackable;
        this.CanBeDropped = itemScriptable.canBeDropped;
        Debug.Log("[i] Item values set");
    }
    #endregion

    #region Publics
    public void UpdateUIText()
    {
        if (this.UIDraggableItem != null && this.UIDraggableItem.ItemAmountText != null)
        {
            if (!this.IsStackable)
            {
                this.UIDraggableItem.ItemAmountText.text = "";
                return;
            }
            this.UIDraggableItem.ItemAmountText.text = $"{this.Amount.ToString()}x";
        }
    }

    public int AddAmount(int amountToAdd)
    {
        if (!this.IsStackable)
        {
            return amountToAdd;
        }

        int newTotal = this.Amount + amountToAdd;

        if (newTotal <= this.MaxStackSize)
        {
            this.Amount = newTotal;
            return 0;
        }
        else
        {
            this.Amount = this.MaxStackSize;
            return newTotal - this.MaxStackSize;
        }
    }

    public void SetAmount(int newAmount)
    {
        if (!this.IsStackable || this.MaxStackSize < newAmount)
        {
            return;
        }

        this.Amount = newAmount;
    }

    // returns true when empty
    public bool RemoveAmount(int amountToRemove = 1)
    {
        if (!this.IsStackable)
        {
            return true;
        }

        this.Amount -= amountToRemove;

        if (this.Amount <= 0)
        {
            this.Amount = 0;
            return true;
        }

        return false;
    }
    #endregion
    
    protected virtual void OnUpdate()
    {

    }

    protected virtual void OnDestroy()
    {
        this.worldItem.EventUpdate -= this.OnUpdate;
        this.worldItem.EventDestroy -= this.OnDestroy;
    }
}
