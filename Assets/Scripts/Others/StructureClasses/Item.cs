using UnityEngine;
using Newtonsoft.Json;

[System.Serializable]
public class Item
{
    #region Variables
    [Header("Item Settings")]
    public scriptableID ScriptableID;
    [JsonIgnore] public string ItemName;

    [JsonIgnore] public int MaxStackSize;
    [JsonIgnore] public int Price;
    [JsonIgnore] public bool CanBeDropped;
    [JsonIgnore] public bool IsStackable;

    [JsonIgnore]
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

    [JsonProperty] private int _amount = 1;
    private bool isProperlyInitialized;
    #endregion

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
        this.Initialize(itemScriptable);
        this.BindEvents(worldItem);

        Debug.Log("[i] New item created");
    }

    private void Initialize(ItemScriptable itemScriptable)
    {
        this.isProperlyInitialized = true;
        this.SetValues(itemScriptable);
    }

    public void CreateWorldObject()
    {
        if (!this.isProperlyInitialized)
        {
            throw new System.Exception("CRITICAL: A child class forgot to call base(ItemScriptable)!");
        }

        if (this.ItemPrefab != null)
        {
            GameObject spawnedItem = Object.Instantiate(this.ItemPrefab);
            if (!spawnedItem.TryGetComponent(out this.worldItem))
            {
                throw new System.Exception("Object doesn�t have WorldItem component");
            }

            this.BindEvents(this.worldItem);
            Debug.Log("[i] New Object created");
        }
        else
        {
            Debug.LogError($"[E]: The provided ItemScriptable \"{this.ScriptableID}\" has no Item prefab");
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
            this.Amount = 1;
            return true;
        }

        return false;
    }

    public virtual void Load(ItemScriptable baseData, WorldItem targetWorldItem = null)
    {
        this.Initialize(baseData);

        if (targetWorldItem == null)
        {
            this.CreateWorldObject();
        }
        else
        {
            this.BindEvents(targetWorldItem);
        }

        Debug.Log($"[i] Base item '{this.ItemName}' successfully re-linked from save.");
    }

    public virtual void Delete()
    {
        if (this.worldItem != null && this.worldItem.gameObject != null)
        {
            Object.Destroy(this.worldItem.gameObject);
        }

        if (this.UIDraggableItem != null && this.UIDraggableItem.gameObject != null)
        {
            Object.Destroy(this.UIDraggableItem.gameObject);
        }

        this.OnDestroy();
        
        this.worldItem = null;
        this.UIDraggableItem = null;
        this.ItemInventory = null;
    }
    #endregion

    protected virtual void OnUpdate()
    {

    }

    protected virtual void OnDestroy()
    {
        if (this.worldItem != null)
        {
            this.worldItem.EventUpdate -= this.OnUpdate;
            this.worldItem.EventDestroy -= this.OnDestroy;
        }
    }

    private void BindEvents(WorldItem targetWorldItem)
    {
        this.worldItem = targetWorldItem;
        this.worldItem.Initialize(this);

        this.worldItem.EventUpdate -= this.OnUpdate;
        this.worldItem.EventDestroy -= this.OnDestroy;

        this.worldItem.EventUpdate += this.OnUpdate;
        this.worldItem.EventDestroy += this.OnDestroy;
    }
}
