public class InputHandler
{
    public InputSystem_Actions Controls;
    public InputSystem_Actions.PlayerActions Player;
    public InputSystem_Actions.UIActions UIActions;

    public InputHandler()
    {
        this.Controls = new();
        this.Player = this.Controls.Player;
        this.UIActions = this.Controls.UI;

        this.Enable();
    }

    public void Enable()
    {
        this.Controls.Enable();
    }

    public void Disable()
    {
        this.Controls.Disable();
    }
}
