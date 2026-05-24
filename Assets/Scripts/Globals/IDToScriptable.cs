using System.Collections.Generic;
using UnityEngine;

[System.Serializable] // Keep so that values can be seen in Unity Inspector
static public class IDToScriptable
{
    static public Dictionary<scriptableIDs, ItemScriptable> AllWorldItems { get; private set; }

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

    static public ItemScriptable? GetObject(scriptableIDs itemID)
    {
        if (!IDExists(itemID))
        {
            Debug.LogWarning($"[w] There is no object with the ID {itemID.ToString()}");
            return null;
        }
        return AllWorldItems[itemID];
    }

    static public bool TryGetObject(scriptableIDs itemID, out ItemScriptable? item)
    {
        item = GetObject(itemID);
        if (item == null)
        {
            Debug.LogWarning($"[w] There is no object with the ID {itemID.ToString()}");
            return false;
        }

        return true;
    }

    static private bool IDExists(scriptableIDs itemID)
    {
        if (AllWorldItems.ContainsKey(itemID))
            return true;
        return false;
    }
}
