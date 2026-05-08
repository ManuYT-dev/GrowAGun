using System.Collections.Generic;
using UnityEngine;

static public class IDToObject
{
    static private Dictionary<string, ItemScriptable> allWorldItems;
    static public ItemScriptable? GetObject(string itemID)
    {
        if (!IDExists(itemID))
            return null;
        return allWorldItems[itemID];
    }

    static public bool TryGetObject(string itemID, out ItemScriptable? item)
    {
        item = GetObject(itemID);
        if (item == null)
            return false;
        return true;
    }

    static private bool IDExists(string itemID)
    {
        if (allWorldItems.ContainsKey(itemID))
            return true;
        return false;
    }
}
