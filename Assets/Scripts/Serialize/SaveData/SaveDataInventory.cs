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
                Item item = this.HotbarItems.ElementAtOrDefault(i);

                if (item == null)
                {
                    continue;
                }

                item.Load(IDToScriptable.GetObject(item.ScriptableID));

                item.worldItem.LoadIntoInventory(inventory.Owner);
                inventory.TryAddHotbar(item, i, true);
            }
        }

        if (this.MainInventoryItems != null)
        {
            for (int i = 0; i < inventory.MainInventory.Length; i++)
            {
                Item item = this.MainInventoryItems.ElementAtOrDefault(i);

                if (item == null)
                {
                    continue;
                }

                item.Load(IDToScriptable.GetObject(item.ScriptableID));

                item.worldItem.LoadIntoInventory(inventory.Owner);
                inventory.TryAddMainInv(item, i);
            }
        }
    }
}
