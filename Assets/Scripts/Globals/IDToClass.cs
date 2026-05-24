using System;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.Progress;

[System.Serializable]
static public class IDToClass
{
    static private Dictionary<itemIDs, Type> AllItemClasses;

    static public void Init()
    {
        AllItemClasses = new()
        {
            { itemIDs.Weapon, typeof(Weapon) },
            { itemIDs.Skateboard, typeof(Skateboard) },
        };
        Debug.Log("[i] IDToClass initialized");
    }

    static public Item CreateItem(itemIDs id)
    {
        return (Item)Activator.CreateInstance(AllItemClasses[id], new object[] { IDToScriptable.GetObject(id)});
    }

    static public Item CreateItem(itemIDs id, WorldItem item)
    {
        // Source - https://stackoverflow.com/a/731637
        // Posted by meandmycode, modified by community. See post 'Timeline' for change history
        // Retrieved 2026-05-14, License - CC BY-SA 3.0
        return (Item)Activator.CreateInstance(AllItemClasses[id], new object[] { IDToScriptable.GetObject(id), item });
    }
}
