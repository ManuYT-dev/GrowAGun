using UnityEngine;

public class Inventory : MonoBehaviour
{
    [SerializeField] private Item[] items = new Item[8];
    [SerializeField] private Transform ItemLocation;
    [SerializeField] private Entity entity;
    private int current_idx;

    public void Start()
    {
        Transform _ = this.transform.Find("Inventory").transform;
        if (_ != null)
        {
            this.ItemLocation = _;
        }
        this.TryGetComponent<Entity>(out this.entity);
    }

    public void Update()
    {
        this.keyHandler();
    }

    public void AddItem(Item newItem)
    {
        for (int i = 0; i < this.items.Length; i++)
        {
            if (this.items[i] == null)
            {
                if (this.ItemLocation != null) newItem.transform.parent = this.ItemLocation;
                this.items[i] = newItem;
                break;
            }
        }
    }

    public void EquipItem(int idx)
    {
        print("Equip called");
        if (this.TryGetComponent<Entity>(out var entity))
        {
            if (this.entity.currentItem != null)
            {
                print("Unequiping");
                this.entity.currentItem.UnEquip();
                this.entity.currentItem.transform.parent = ItemLocation;
            }
            entity.HoldItem(this.items[idx]);
            this.current_idx = idx;
            print("Equiping");
        }
    }

    public void keyHandler()
    {
        if (Input.GetButtonDown("Slot1"))
        {
            this.EquipItem(0);
        }
        if (Input.GetButtonDown("Slot2"))
        {
            this.EquipItem(1);
        }
        if (Input.GetButtonDown("Drop"))
        {
            this.entity.DropItem();
            this.items[this.current_idx] = null;
        }
    }
}
