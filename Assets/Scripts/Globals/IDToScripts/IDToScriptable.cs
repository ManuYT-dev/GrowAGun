using System.Collections.Generic;
using UnityEngine;

[System.Serializable] // Keep so that values can be seen in Unity Inspector
static public class IDToScriptable
{
    static public Dictionary<scriptableID, ItemScriptable> AllWorldItems { get; private set; }

    static public void Init()
    {
        AllWorldItems = new();
        ItemScriptable[] itemScriptables = Resources.LoadAll<ItemScriptable>("Scriptables");

        foreach (ItemScriptable item in itemScriptables)
        {
            try
            {
                AllWorldItems.Add(item.ScriptableID, item);
            }
            catch
            {
                Debug.LogWarning("[w] ItemID is already added to ItemScriptable list");
                continue;
            }
        }
        Debug.Log("[i] IDToScriptable initialized");
    }

    static public ItemScriptable? GetObject(scriptableID itemID)
    {
        if (!IDExists(itemID))
        {
            Debug.LogWarning($"[w] There is no object with the ID {itemID.ToString()}");
            return null;
        }
        return AllWorldItems[itemID];
    }

    static public bool TryGetObject(scriptableID itemID, out ItemScriptable? item)
    {
        item = GetObject(itemID);
        if (item == null)
        {
            Debug.LogWarning($"[w] There is no object with the ID {itemID.ToString()}");
            return false;
        }
        return true;
    }

    static private bool IDExists(scriptableID itemID)
    {
        if (AllWorldItems.ContainsKey(itemID))
            return true;
        return false;
    }
}
