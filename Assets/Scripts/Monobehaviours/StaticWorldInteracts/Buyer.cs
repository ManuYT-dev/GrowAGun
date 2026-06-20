using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(SphereCollider))]
public class Buyer : Interactable
{
    private BuyerUI buyerUI;
    private Player player;
    private bool playerInvOpenedBeforeInteract = false;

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
        this.playerInvOpenedBeforeInteract = this.player.inInv;

        if (!this.playerInvOpenedBeforeInteract)
            this.player.HandleInv(true, false);

        InputHandler.General.MenuClose.performed += close;

        this.gameObject.AddComponent<SphereCollider>();
        this.gameObject.GetComponents<SphereCollider>()[1].radius = 15f;
        this.gameObject.GetComponents<SphereCollider>()[1].isTrigger = true;

        this.buyerUI.inventoryPlayer = this.player.inventory;
        this.buyerUI.opened = true;
    }

    private void closeInv(bool withcollider)
    {
        buyerUI.ReturnItems(true);

        this.InvUIParent.gameObject.SetActive(false);
        if (!this.playerInvOpenedBeforeInteract || withcollider)
            player.HandleInv(false, playerInvOpenedBeforeInteract);

        InputHandler.General.MenuClose.performed -= close;

        SphereCollider[] colliders = this.gameObject.GetComponents<SphereCollider>();
        if (2 <= colliders.Length)
            Destroy(colliders[1]);

        this.buyerUI.opened = false;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.TryGetComponent(out player))
        {
            closeInv(true);
        }
    }

    private void close(InputAction.CallbackContext callback)
    {
        closeInv(false);
    }
}
