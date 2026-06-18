using System;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
static public class IDToClass
{
    static private Dictionary<ItemType, Type> AllItemClasses;

    static public void Init()
    {
        AllItemClasses = new()
        {
            { ItemType.Weapon, typeof(Weapon) },
            { ItemType.Skateboard, typeof(Skateboard) },
            { ItemType.Pot, typeof(Pot) },
            { ItemType.SeedDetector, typeof(SeedDetektor) },
            { ItemType.Attachment, typeof(Attachment) },
            { ItemType.Seed, typeof(SeedClass) },
            { ItemType.Magazine, typeof(Magazine)},
        };
        Debug.Log("[i] IDToClass initialized");
    }

    static public Item CreateItem(scriptableID id)
    {
        ItemScriptable scriptable = IDToScriptable.GetObject(id);

        if (scriptable == null) {
            Debug.LogWarning("[w] Item has not ScriptableID");
            return null;
        }

        Type classType = AllItemClasses[scriptable.itemType];
        Debug.Log("[i] Item created");
        return (Item)Activator.CreateInstance(classType, new object[] { scriptable});
    }

    static public Item CreateItem(scriptableID id, WorldItem item)
    {
        ItemScriptable scriptable = IDToScriptable.GetObject(id);

        if (scriptable == null) {
            Debug.LogWarning("[w] Item has not ScriptableID");
            return null;
        }

        Type classType = AllItemClasses[scriptable.itemType];
        Debug.Log("[i] Item created with WorldItem");
        return (Item)Activator.CreateInstance(classType, new object[] { scriptable, item });
    }
}
