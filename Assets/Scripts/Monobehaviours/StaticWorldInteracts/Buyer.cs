using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(SphereCollider))]
public class Buyer : Interactable
{
    #region Variables without properties
    [Header("Backand Data")]
    private BuyerUI buyerUI;
    private Player player;

    private bool playerInvOpenedBeforeInteract = false;

    [Header("Inventory UI")]
    public Transform InvUIParent;
    #endregion

    #region Base Unity functions
    public override void Start()
    {
        base.Start();

        string keyboardKey = InputHandler.Items.Interact.GetBindingDisplayString(
        0,
        "Keyboard&Mouse"
        );
        this.InteractionText = $"Press {keyboardKey} to talk to the Buyer";

        this.buyerUI = InvUIParent.GetComponent<BuyerUI>();
    }
    #endregion

    #region Functions for UI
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

        if (!this.playerInvOpenedBeforeInteract || withcollider)
            player.HandleInv(false, playerInvOpenedBeforeInteract);

        this.InvUIParent.gameObject.SetActive(false);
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
    #endregion
}
