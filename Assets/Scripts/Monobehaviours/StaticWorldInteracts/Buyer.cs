using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(SphereCollider))]
public class Buyer : Interactable
{
    private BuyerUI buyerUI;
    private Player player;

    [Header("Inventory UI")]
    public Transform InvUIParent;

    public override void Start()
    {
        string keyboardKey = InputHandler.Items.Interact.GetBindingDisplayString(
        0,
        "Keyboard&Mouse"
        );
        this.InteractionText = $"Press {keyboardKey} to talk to the Buyer";

        base.Start();

        this.buyerUI = InvUIParent.GetComponent<BuyerUI>();
    }
    
    protected override void Interact(Entity interactingEntity)
    {
        this.InvUIParent.gameObject.SetActive(true);

        this.player = interactingEntity as Player;
        this.player.OpenInv(new());

        InputHandler.General.MenuClose.performed += close;

        this.gameObject.AddComponent<SphereCollider>();
        this.gameObject.GetComponents<SphereCollider>()[1].radius = 15f;
        this.gameObject.GetComponents<SphereCollider>()[1].isTrigger = true;

        this.buyerUI.inventoryPlayer = this.player.inventory;
        this.buyerUI.opened = true;
    }

    private void closeInv()
    {
        this.buyerUI.opened = false;
        this.InvUIParent.gameObject.SetActive(false);
        player.CloseInv(new());

        InputHandler.General.MenuClose.performed -= close;

        SphereCollider[] colliders = this.gameObject.GetComponents<SphereCollider>();
        if (2 <= colliders.Length)
            Destroy(colliders[1]);
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.TryGetComponent(out player))
        {
            closeInv();
        }
    }

    private void close(InputAction.CallbackContext callback)
    {
        closeInv();
    }
}
