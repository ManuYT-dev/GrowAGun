using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SaveDataItems
{
    public List<Item> HotbarItems = new();
    public List<Item> MainInvItems = new();

    public SaveDataItems() { }

    public void Save()
    {
        GameObject player = GameObject.FindWithTag("Player");
        if (player == null) return;

        if (player.TryGetComponent(out Inventory inventory))
        {
            this.HotbarItems = inventory.Hotbar.ToList();
        }
    }

    public void Load()
    {
        GameObject player = GameObject.FindWithTag("Player");
        if (player == null) return;

        if (player.TryGetComponent(out Inventory inventory))
        {
            foreach (Item item in this.HotbarItems)
            {
                inventory.AddItem(item);
            }
        }
    }
}
