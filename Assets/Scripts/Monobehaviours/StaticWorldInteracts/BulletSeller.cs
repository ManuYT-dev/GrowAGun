using UnityEngine;
using UnityEngine.InputSystem;

public class BulletSeller:Interactable
{
    public GameObject UI;

    private SphereCollider capsuleCollider;

    public override void Start()
    {
        base.Start();

        string keyboardKey = InputHandler.Items.Interact.GetBindingDisplayString(
        0,
        "Keyboard&Mouse"
        );
        this.InteractionText = $"{keyboardKey} to open Bulletshop";
    }

    protected override void Interact(Entity interactingEntity)
    {
        UI.gameObject.SetActive(true);
        UI.GetComponent<AmmoSellerUI>().Player = interactingEntity as Player;

        GlobalVariables.Instance.InUI = true;

        this.capsuleCollider = this.gameObject.AddComponent<SphereCollider>();
        this.capsuleCollider.isTrigger = true;
        this.capsuleCollider.radius = 7;

        InputHandler.General.MenuClose.performed += this.Close;
    }

    private void OnTriggerExit(Collider other)
    {
        SphereCollider capsuleCollider = this.gameObject.GetComponent<SphereCollider>();
        capsuleCollider.enabled = false;

        SphereCollider[] colliders = this.gameObject.GetComponents<SphereCollider>();
        if (2 <= colliders.Length)
            Destroy(colliders[1]);

        this.Close(new());
    }

    private void Close(InputAction.CallbackContext obj)
    {
        this.UI.SetActive(false);
        GlobalVariables.Instance.InUI = false;

        InputHandler.General.MenuClose.performed -= this.Close;
    }
}

