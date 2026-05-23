using UnityEngine;

[System.Serializable]
public class WorldItemSerialize
{
    public itemIDs ItemID;
    public ScriptableObject? ObjectSpecificScriptable;
    public SerializableVector3 Positon;
    public SerializableQuaternion Rotation;

    public WorldItemSerialize() { }

    public WorldItemSerialize(WorldItem worldItem)
    {
        this.Save(worldItem);
    }

    public void Save(WorldItem worldItem)
    {
        this.ItemID = worldItem.ItemID;
        this.ObjectSpecificScriptable = worldItem.ObjectSpecificScriptable;
        this.Positon = new(worldItem.transform.position);
        this.Rotation = new(worldItem.transform.rotation);
    }

    public void Load()
    {
        if (!IDToScriptable.TryGetObject(this.ItemID, out ItemScriptable itemScriptable))
        {
            return;
        }

        if (itemScriptable.itemPrefab == null)
        {
            Debug.LogWarning($"[w] The given itemScriptable with the name {itemScriptable.itemName} has no itemPrefab");
            return;
        }

        GameObject item = Object.Instantiate(itemScriptable.itemPrefab);
        if (!item.TryGetComponent(out WorldItem worldItem))
        {
            Debug.LogWarning($"[w] The given itemPrefab with the name {itemScriptable.itemPrefab.name} has no WorldItem component");
            return;
        }

        worldItem.Load(this);
    }
}
