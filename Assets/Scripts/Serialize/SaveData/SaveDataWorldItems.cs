using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SaveDataWorldItems
{
    public List<WorldItemSerialize> SerializeWorldItems = new();
    private WorldItem[] SceneWorldItems
    {
        get => GameObject.FindObjectsByType<WorldItem>(FindObjectsSortMode.None);
    }

    public SaveDataWorldItems() { }

    public void GatherSceneWorldItems()
    {
        this.SerializeWorldItems.Clear();

        foreach (WorldItem worldItem in this.SceneWorldItems)
        {
            if (worldItem.IsEquipped)
            {
                continue;
            }

            else if (worldItem.ItemData is SeedClass seed)
            {
                if (seed.Planted)
                {
                    continue;
                }
            }

            else if (worldItem.ItemData is Attachment attachment)
            {
                if (attachment.IsEquiped)
                {
                    continue;
                }
            }

                this.SerializeWorldItems.Add(new(worldItem));
        }
    }

    public void Load()
    {
        foreach (WorldItem worldItem in this.SceneWorldItems)
        {
            GameObject.Destroy(worldItem.gameObject);
        }

        foreach (WorldItemSerialize worldItem in this.SerializeWorldItems)
        {
            worldItem.Load();
        }
    }
}
