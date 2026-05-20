using UnityEngine;
public static class InputHandler
{
    public static InputSystem_Actions Controls { get; private set; }
    public static InputSystem_Actions.PlayerActions Player { get; private set; }
    public static InputSystem_Actions.UIActions UIActions { get; private set; }

    public static void Init()
    {
        InputHandler.Controls = new();
        InputHandler.Player = InputHandler.Controls.Player;
        InputHandler.UIActions = InputHandler.Controls.UI;
        Debug.Log("[i] InputHandler initialized");

        InputHandler.Enable();
    }

    public static void Enable()
    {
        InputHandler.Controls.Enable();
        Debug.Log("[i] Controls enabled");
    }

    public static void Disable()
    {
        InputHandler.Controls.Disable();
        Debug.Log("[i] Controls disabled");
    }
}
