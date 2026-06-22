using UnityEngine;
using UnityEngine.InputSystem;

public class Medic:Interactable
{
    private Player player;
    public override void Start()
    {
        base.Start();
        string keyboardKey = InputHandler.Items.Interact.GetBindingDisplayString(
        0,
        "Keyboard&Mouse"
        );
        this.InteractionText = $"{keyboardKey} to Buy Heal 1HP = $1";
    }
    protected override void Interact(Entity interactingEntity)
    {
        this.player = interactingEntity as Player;

        this.BuyHP();
    }

    private void BuyHP()
    {
        if(this.player == null || this.player.Health == 100)
        {
            return;
        }

        float healNeeded = 100 - this.player.Health;

        if(healNeeded > this.player.Money)
        {
            this.player.UpdateHP(this.player.Health + this.player.Money);
            this.player.Money = 0;
        }
        else
        {
            float payAmmount = 100f - this.player.Health;

            this.player.UpdateHP(100f);
            this.player.Money -= payAmmount;
        }
    }
}
