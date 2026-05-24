using System.Collections.Generic;
using System.Linq;

public class SaveDataInventory
{
    public Item[] HotbarItems;
    public Item[] MainInventoryItems;

    public SaveDataInventory() { }

    public void GatherItems(Inventory inventory)
    {
        this.HotbarItems = inventory.Hotbar;
        this.MainInventoryItems = inventory.MainInventory;
        inventory.UnEquipCurrentIDX();
    }

    public void WriteItems(Inventory inventory)
    {
        if (this.HotbarItems != null)
        {
            for (int i = 0; i < inventory.Hotbar.Length; i++)
            {
                inventory.TryAddHotbar(this.HotbarItems.ElementAtOrDefault(i), i, true);
            }
        }

        if (this.MainInventoryItems != null)
        {
            for (int i = 0; i < inventory.MainInventory.Length; i++)
            {
                inventory.TryAddMainInv(this.MainInventoryItems.ElementAtOrDefault(i), i);
            }
        }
    }
}
