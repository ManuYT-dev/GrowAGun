[System.Serializable]
public class PlayerSerialize : EntitySerialize
{
    public int CurrentASPStage;
    public float Money;
    public float ASP;
    public SaveDataInventory dataInventory;

    public PlayerSerialize() { }

    public PlayerSerialize(Player player): base(player)
    {
        this.dataInventory = new();
        this.dataInventory.GatherItems(player.inventory);

        this.CurrentASPStage = player.CurrentASPStage;
        this.Money = player.Money;
        this.ASP = player.ASP;
    }

    public override void UpdateValues(Entity entity)
    {
        base.UpdateValues(entity);
        if (entity is Player player)
        {
            this.dataInventory.WriteItems(player.inventory);
            player.Load(this);
        }
    }
}
