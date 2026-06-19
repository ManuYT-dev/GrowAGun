using UnityEngine;
using UnityEngine.InputSystem;

public class Buyer : Interactable
{
    private Inventory inventory;

    [Header("Inventory UI")]
    public GameObject slotPrefab;
    public Transform hotbarUIParent;
    public Transform mainInvUIParent;
    public GameObject draggableItemPrefab;

    private void Awake()
    {
        this.inventory = this.gameObject.AddComponent<Inventory>();
        this.inventory.Instantiate(10, 30, this.slotPrefab, this.hotbarUIParent, this.mainInvUIParent, this.draggableItemPrefab, true);
    }

    public override void Start()
    {
        string keyboardKey = InputHandler.Items.Interact.GetBindingDisplayString(
        0,
        "Keyboard&Mouse"
        );
        this.InteractionText = $"Press {keyboardKey} to talk to the Buyer";

        base.Start();
    }
    
    protected override void Interact(Entity interactingEntity)
    {
        
    }
}
