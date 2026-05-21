using UnityEngine;

[System.Serializable]
public class PlayerSerialize : EntitySerialize
{
    // The Player subclass adds inventory data to the save file
    public string Bonus;

    public PlayerSerialize(Player player) : base(player)
    {

    }

    public override void UpdateValues(Entity entity)
    {
        base.UpdateValues(entity);
        if (entity is Player player)
        {
            player.TESTVAR = this.Bonus;
        }
    }
}

