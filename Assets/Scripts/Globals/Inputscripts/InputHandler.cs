using UnityEngine;
using UnityEngine.InputSystem;
public static class InputHandler
{
    public static InputSystem_Actions Controls { get; private set; }
    public static InputSystem_Actions.PlayerActions Player { get; private set; }
    public static InputSystem_Actions.ItemsActions Items { get; private set; }
    public static InputSystem_Actions.InventoryActions Inventory { get; private set; }
    public static InputSystem_Actions.WeaponActions Weapons { get; private set; }
    public static InputSystem_Actions.GeneralActions General { get; private set; }
    public static InputSystem_Actions.UIActions UIActions { get; private set; }

    public static void Init()
    {
        InputHandler.Controls = new();

        string savedRebinds = PlayerPrefs.GetString(Enum_PlayerPrefs.UserKeybinds.ToString(), string.Empty);
        if (!string.IsNullOrEmpty(savedRebinds))
        {
            InputHandler.Controls.asset.LoadBindingOverridesFromJson(savedRebinds);
        }

        InputHandler.Player = InputHandler.Controls.Player;
        InputHandler.Items = InputHandler.Controls.Items;
        InputHandler.Inventory = InputHandler.Controls.Inventory;
        InputHandler.Weapons = InputHandler.Controls.Weapon;
        InputHandler.General = InputHandler.Controls.General;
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
    public static void Reset()
    {
        InputHandler.Controls.Disable();
        InputHandler.Controls.Dispose();
        InputHandler.Init();
        InputHandler.Controls.Enable();
    }
}
