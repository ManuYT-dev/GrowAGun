using UnityEngine;

[System.Serializable]
public class WorldItemSerialize
{
    public scriptableID ScriptableID;
    public SerializableVector3 Positon;
    public SerializableQuaternion Rotation;
    public Item SavedItemData;

    public WorldItemSerialize() { }

    public WorldItemSerialize(WorldItem worldItem)
    {
        this.Save(worldItem);
    }

    public void Save(WorldItem worldItem)
    {
        this.ScriptableID = worldItem.ScriptableID;
        this.Positon = new(worldItem.transform.position);
        this.Rotation = new(worldItem.transform.rotation);
        this.SavedItemData = worldItem.ItemData;
    }

    public void Load()
    {
        if (!IDToScriptable.TryGetObject(this.ScriptableID, out ItemScriptable itemScriptable))
        {
            return;
        }

        if (itemScriptable.itemPrefab == null)
        {
            Debug.LogWarning($"[w] The given itemScriptable with the name {itemScriptable.itemName} has no itemPrefab");
            return;
        }

        GameObject item = Object.Instantiate(itemScriptable.itemPrefab, this.Positon.ToVector3(), this.Rotation.ToQuaternion());
        if (!item.TryGetComponent(out WorldItem worldItem))
        {
            Debug.LogWarning($"[w] The given itemPrefab with the name {itemScriptable.itemPrefab.name} has no WorldItem component");
            return;
        }

        worldItem.Load(this);
    }
}
