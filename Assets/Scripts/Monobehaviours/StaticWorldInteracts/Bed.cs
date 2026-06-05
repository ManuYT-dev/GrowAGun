using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Bed: Interactable
{
    [SerializeField] private int IDX;

    public override void Start()
    {
        base.Start();

        string keyboardKey = InputHandler.Items.Interact.GetBindingDisplayString(
        0,
        "Keyboard&Mouse"
        );
        this.InteractionText = $"Press {keyboardKey} to set spawnpoint.";
    }
    protected override void Interact(Entity interactingEntity)
    {
        GlobalVariables.Instance.CurrentSpawnIDX = IDX;
        Debug.Log("[i] Selected Spawnpoint");
    }
}
