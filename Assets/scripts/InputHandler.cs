public static class InputHandler
{
    public static InputSystem_Actions Controls;
    public static InputSystem_Actions.PlayerActions Player;
    public static InputSystem_Actions.UIActions UIActions;

    public static void init()
    {
        InputHandler.Controls = new();
        InputHandler.Player = InputHandler.Controls.Player;
        InputHandler.UIActions = InputHandler.Controls.UI;

        InputHandler.Enable();
    }

    public static void Enable()
    {
        InputHandler.Controls.Enable();
    }

    public static void Disable()
    {
        InputHandler.Controls.Disable();
    }
}
