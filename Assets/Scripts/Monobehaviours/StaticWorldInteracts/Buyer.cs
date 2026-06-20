using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(SphereCollider))]
public class Buyer : Interactable
{
    #region Variables without properties
    [Header("Backend Data")]
    private BuyerUI buyerUI;
    private Player _player;
    private Player player
    {
        get
        {
            return _player;
        }
        set
        {
            this._player = value;
            if (this.buyerUI  != null)
                this.buyerUI.player = value;
        }
    }

    private bool playerInvOpenedBeforeInteract = false;
    private bool interacted;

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

        Debug.Log("Buyer started");
    }
    #endregion

    #region Functions for UI
    protected override void Interact(Entity interactingEntity)
    {
        if (!this.interacted)
        {
            this.InvUIParent.gameObject.SetActive(true);

            if (!interactingEntity.gameObject.TryGetComponent(out Player p))
            {
                Debug.LogError($"Player is null while interacting with Buyer! InteractingEntity: {interactingEntity.ToString()}");
                return;
            }

            this.player = p;
            this.playerInvOpenedBeforeInteract = this.player.inInv;

            if (!this.playerInvOpenedBeforeInteract)
                this.player.HandleInv(true, this.playerInvOpenedBeforeInteract);

            InputHandler.General.MenuClose.performed += close;

            this.gameObject.AddComponent<SphereCollider>();
            this.gameObject.GetComponents<SphereCollider>()[1].radius = 15f;
            this.gameObject.GetComponents<SphereCollider>()[1].isTrigger = true;

            this.buyerUI.inventoryPlayer = this.player.inventory;
            this.buyerUI.opened = true;
            this.interacted = true;
            Debug.Log("Interacted with Buyer and opened inv");
        }        
    }

    private void closeInv(bool withcollider)
    {
        this.buyerUI.ReturnItems(true);

        if (!this.playerInvOpenedBeforeInteract || withcollider)
            this.player.HandleInv(false, this.playerInvOpenedBeforeInteract);

        this.InvUIParent.gameObject.SetActive(false);
        InputHandler.General.MenuClose.performed -= close;

        SphereCollider[] colliders = this.gameObject.GetComponents<SphereCollider>();

        if (2 <= colliders.Length)
            Destroy(colliders[1]);

        this.buyerUI.opened = false;
        this.interacted = false;

        Debug.Log("Closed Buyer Inv");
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.TryGetComponent(out Player p))
        {
            this.player = p;
            this.closeInv(true);
        }
    }

    private void close(InputAction.CallbackContext callback)
    {
        this.closeInv(false);       
    }
    #endregion
}
