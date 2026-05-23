using UnityEngine;
using Newtonsoft.Json;

[System.Serializable]
public class Item
{
    [Header("Item Settings")]
    public itemIDs itemID;
    public string ItemName;

    public int MaxStackSize;
    public int Price;
    public bool CanBeDropped;
    public bool IsStackable;
    public int Amount = 1;

    public SerializableVector3 savedPosition;
    public SerializableQuaternion savedRotation;

    [JsonIgnore] public Sprite ItemIcon;
    [JsonIgnore] public GameObject ItemPrefab;
    [JsonIgnore] public Inventory ItemInventory;
    [JsonIgnore] public WorldItem worldItem;

    private bool isProperlyInitialized;

    protected Item()
    {
    }

    public Item(ItemScriptable itemScriptable)
    {
        this.isProperlyInitialized = true;
        this.SetValues(itemScriptable);
        this.CreateWorldObject();
        if (this.worldItem != null)
            this.worldItem.EventUpdate += OnUpdate;
        Debug.Log("[i] New item created");
    }

    public Item(ItemScriptable itemScriptable, WorldItem worldItem)
    {
        this.isProperlyInitialized = true;
        this.SetValues(itemScriptable);
        this.worldItem = worldItem;
        this.worldItem.EventUpdate += OnUpdate;
        Debug.Log("[i] New item created");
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
                throw new System.Exception("Object doesn´t have WorldItem component");
            }
            this.worldItem.Initialize(this);
            Debug.Log("[i] New Object created");
        }
        else
        {
            Debug.LogError("Error: The provided ItemScriptable has no Item prefab");
        }
    }

    protected virtual void OnUpdate()
    {

    }

    private void SetValues(ItemScriptable itemScriptable)
    {
        if (!this.isProperlyInitialized)
        {
            throw new System.Exception("CRITICAL: A child class forgot to call base(ItemScriptable)!");
        }

        this.itemID = itemScriptable.itemID;
        this.ItemName = itemScriptable.itemName;
        this.ItemIcon = itemScriptable.itemIcon;
        this.ItemPrefab = itemScriptable.itemPrefab;
        this.MaxStackSize = itemScriptable.maxStackSize;
        this.Price = itemScriptable.Price;
        this.IsStackable = itemScriptable.isStackable;
        this.CanBeDropped = itemScriptable.canBeDropped;
        Debug.Log("[i] Item values set");
    }
}
