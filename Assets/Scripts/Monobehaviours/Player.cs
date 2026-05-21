using UnityEngine;

public class Player : Entity
{
    [Header("Inventory UI")]
    public GameObject slotPrefab;
    public Transform hotbarUIParent;
    public Transform mainInvUIParent;
    public GameObject draggableItemPrefab;

    private Inventory inventory;
    private CharacterControlMovement characterControlMovement;
    public string TESTVAR;

    void Awake()
    {
        this.Health = 100;

        this.inventory = this.gameObject.AddComponent<Inventory>();
        this.inventory.Instantiate(10, 30, this.slotPrefab, this.hotbarUIParent, this.mainInvUIParent, this.draggableItemPrefab, true);

        this.characterControlMovement = this.gameObject.AddComponent<CharacterControlMovement>();
        this.characterControlMovement.Instantiate(true);

        this.gameObject.AddComponent<ItemInteractor>();
        Debug.Log("[i] Player initialized");
    }
}
