using System;
using System.Collections.Generic;


[System.Serializable]
static public class IDToClass
{
    static private Dictionary<itemIDs, Type> AllItemClasses;

    static public void Init()
    {
        // () => ist wie normales lambda aber das du keine werte reinballerst

        AllItemClasses = new()
        {
            { itemIDs.Weapon, typeof(Weapon) },
            { itemIDs.Skateboard, typeof(Skateboard) },
        };
    }

    // Gemini: wie kann ich einen type callen
    // Antwort: Activator.CreateInstance(Type)
    // Ende

    static public Item CreateItem(itemIDs id)
    {
        return (Item)Activator.CreateInstance(AllItemClasses[id]);
    }

    static public Item CreateItem(itemIDs id, WorldItem item)
    {
        return (Item)Activator.CreateInstance(AllItemClasses[id], item);
    }
}
