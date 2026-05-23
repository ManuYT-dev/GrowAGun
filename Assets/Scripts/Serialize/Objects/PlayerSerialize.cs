using UnityEngine;

[System.Serializable]
public class PlayerSerialize : EntitySerialize
{
    public SaveDataInventory dataInventory;
    public PlayerSerialize() { }

    public PlayerSerialize(Player player): base(player)
    {
        this.dataInventory = new();
        this.dataInventory.GatherItems(player.inventory);
    }

    public override void UpdateValues(Entity entity)
    {
        base.UpdateValues(entity);
        if (entity is Player player)
        {
            this.dataInventory.WriteItems(player.inventory);
        }
    }
}

