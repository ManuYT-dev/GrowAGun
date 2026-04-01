using UnityEngine;


[SelectionBase] // Verhindert, dass man versehentlich Kinder des Objekts im Editor anklickt
public class Item : Interactable
{
    [Header("State")]
    public bool isEquipped = false;
    [SerializeField] bool _isonground = true;
    public bool IsOnGround
    {
        get
        {
            return _isonground;
        }
        set
        {
            _isonground = value;
            if (value)
            {
                this.ShowText();
            }
            else
            {
                this.HideText();
            }
        }
    }

    [Header("Visuals")]
    private Inventory cachedInventory;

    public override void Interact(Entity interacting_entity)
    {
        this.cachedInventory = interacting_entity.gameObject.GetComponent<Inventory>();
        this.Pickup();
    }

    public void Equip()
    {
        this.isEquipped = true;
        this.IsOnGround = false;
        this.Show();
    }

    public void UnEquip()
    {
        this.isEquipped = false;
        this.IsOnGround = false;
        this.Hide();
    }

    public void Pickup()
    {
        if (!IsOnGround) return;

        if (cachedInventory != null)
        {
            cachedInventory.AddItem(this);
            this.UnEquip(); // Wir ballern es nur ins Inv nicht instant equipen
        }
    }

    public void Drop()
    {
        IsOnGround = true;
        isEquipped = false;
        this.gameObject.transform.parent = null;
    }

    public void Hide()
    {
        this.gameObject.SetActive(false);
    }

    public void Show()
    {
        this.gameObject.SetActive(true);
    }
}
