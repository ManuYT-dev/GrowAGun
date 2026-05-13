using System;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
static public class IDToClass
{
    static public Dictionary<itemIDs, Func<Item>> AllItemClasses { get; private set; }

    static public void Init()
    {
        AllItemClasses = new();
        AllItemClasses.Add(itemIDs.Weapon, () => new Weapon());
        AllItemClasses.Add(itemIDs.Skateboard, () => new Skateboard());
    }

    // Gemini: wie kann ich den richtigen typ aus dictionary callen und nicht item
    static public T CreateItemAs<T>(itemIDs id) where T : Item
    {
        // Holt das Item und wandelt es direkt in den gewünschten Typ um
        return (T)AllItemClasses[id]();
    }
    // Gemini end
}
