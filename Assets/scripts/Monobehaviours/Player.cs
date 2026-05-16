using UnityEngine;

public class Player : Entity
{
    private Inventory inventory;
    private CharacterControlMovement characterControlMovement;

    void Awake()
    {
        this.Health = 100;

        this.inventory = this.gameObject.AddComponent<Inventory>();
        this.inventory.Instantiate(10, 30, true);

        this.characterControlMovement = this.gameObject.AddComponent<CharacterControlMovement>();
        this.characterControlMovement.Instantiate(true);

        this.gameObject.AddComponent<ItemInteractor>();
    }
}
