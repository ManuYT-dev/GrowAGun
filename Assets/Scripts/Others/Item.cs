using UnityEngine;

[System.Serializable]
public class Item
{
    public itemIDs itemID;
    public string ItemName;

    public int MaxStackSize;
    public int Price;
    public bool CanBeDropped;
    public bool IsStackable;
    public int Amount = 1;

    public SerializableVector3 savedPosition;
    public SerializableQuaternion savedRotation;

    public Sprite ItemIcon;
    public GameObject ItemPrefab;
    public Inventory ItemInventory;
    public WorldItem worldItem;

    protected Item()
    {
        // Never call this constructor its a dummy for children
        throw new System.Exception("Never call this constructor its a dummy for children");
    }

    public Item(ItemScriptable itemScriptable): base()
    {
        this.SetValues(itemScriptable);
        this.CreateWorldObject();
        this.worldItem.EventUpdate += OnUpdate;
        Debug.Log("[i] New item created");
    }

    public Item(ItemScriptable itemScriptable, WorldItem worldItem)
    {
        this.SetValues(itemScriptable);
        this.worldItem = worldItem;
        this.worldItem.EventUpdate += OnUpdate;
        Debug.Log("[i] New item created");
    }

    public void CreateWorldObject()
    {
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
    }

    protected virtual void OnUpdate()
    {

    }

    private void SetValues(ItemScriptable itemScriptable)
    {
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
