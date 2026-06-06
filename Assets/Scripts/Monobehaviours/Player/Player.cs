using System.IO;
using UnityEngine;

public class Player : Entity
{
    [Header("Inventory UI")]
    public GameObject slotPrefab;
    public Transform hotbarUIParent;
    public Transform mainInvUIParent;
    public GameObject draggableItemPrefab;

    public Inventory inventory;
    private CharacterControlMovement characterControlMovement;
    private bool isShooting = false;

    void Awake()
    {
        this.Health = 100;

        this.inventory = this.gameObject.AddComponent<Inventory>();
        this.inventory.Instantiate(10, 30, this.slotPrefab, this.hotbarUIParent, this.mainInvUIParent, this.draggableItemPrefab, true);

        this.characterControlMovement = this.gameObject.AddComponent<CharacterControlMovement>();
        this.characterControlMovement.Instantiate(true);

        this.InitiateInputs();

        this.gameObject.AddComponent<ItemInteractor>();
        Debug.Log("[i] Player initialized");
    }

    protected void Update()
    {
        if (GlobalVariables.Instance == null || GlobalVariables.Instance.InUI)
            return;

        if (this.isShooting && this.CurrentItem != null && this.CurrentItem.ItemData is Weapon weapon)
        {
            Vector3 shootOrigin = GlobalVariables.Instance.CurrentCamera.transform.position;
            Vector3 shootDirection = GlobalVariables.Instance.CurrentCamera.transform.forward;
            weapon.Shoot(shootOrigin, shootDirection);

            if (!weapon.fullAuto)
                this.isShooting = false;
        }
    }

    private void InitiateInputs()
    {
        InputHandler.Weapons.Reload.performed += _ =>
        {
            if (this.CurrentItem != null && this.CurrentItem.ItemData is Weapon weapon)
                weapon.Reload(weapon.magazine.MaxAmmo, weapon.magazine.AmmoType);
        };

        // Shooting
        InputHandler.Items.Primary.started += _ => this.isShooting = true;
        InputHandler.Items.Primary.canceled += _ => this.isShooting = false;

        // Scoping
        InputHandler.Items.Secondary.started += _ =>
        {
            if (this.CurrentItem != null && this.CurrentItem.ItemData is Weapon weapon)
                weapon.ZoomIn();
        };

        InputHandler.Items.Secondary.canceled += _ =>
        {
            if (this.CurrentItem != null && this.CurrentItem.ItemData is Weapon weapon)
                weapon.ZoomOut();
        };
    }
}
