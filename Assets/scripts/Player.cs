using UnityEngine;

public class Player : Entity
{
    [SerializeField] Camera FPCamera;
    private Inventory inventory;
    private CharacterControlMovement characterControlMovement;

    void Awake()
    {
        this.inventory = this.gameObject.AddComponent<Inventory>();
        this.inventory.Instantiate(8, true);

        this.characterControlMovement = this.gameObject.AddComponent<CharacterControlMovement>();
        this.characterControlMovement.Instantiate(this.FPCamera, true);
    }
}
