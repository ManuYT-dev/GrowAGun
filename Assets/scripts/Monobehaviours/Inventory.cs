using UnityEngine;

public class Inventory: MonoBehaviour
{
    [SerializeField] private WorldItem[] Hotbar;
    [SerializeField] private Transform ItemLocation;
    [SerializeField] Entity entity;
    [SerializeField] int current_idx;

    protected void Start()
    {
        Transform _ = this.transform.Find("Inventory");
        if (_ != null)
        {
            this.ItemLocation = _;
        }
        this.TryGetComponent(out this.entity);
    }

    protected void Update()
    {
        this.KeyHandler();
    }

    public void Instantiate(int HotbarSlots, bool CreateInventoryLocation = false)
    {
        this.Hotbar = new WorldItem[HotbarSlots];
        if (CreateInventoryLocation && this.gameObject.transform.Find("Inventory") == null)
        {
            GameObject itemlocation = new("Inventory");
            itemlocation.transform.parent = this.gameObject.transform;
            this.ItemLocation = itemlocation.transform;
        }
    }

    public void AddItem(WorldItem newItem)
    {
        for (int i = 0; i < this.Hotbar.Length; i++)
        {
            if (this.Hotbar[i] == null)
            {
                if (this.ItemLocation != null) newItem.transform.parent = this.ItemLocation;
                this.Hotbar[i] = newItem;
                break;
            }
        }
    }

    public void EquipItem(int idx)
    {
        if (this.TryGetComponent<Entity>(out var entity))
        {
            WorldItem CurItem = this.entity.CurrentItem;
            if (CurItem != null)
            {
                CurItem.UnEquip();
                if (this.ItemLocation != null) CurItem.transform.parent = this.ItemLocation;
                else CurItem.transform.parent = null;
            }
            entity.HoldItem(this.Hotbar[idx]);
            this.current_idx = idx;
        }
    }

    private void KeyHandler()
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
            if (this.current_idx == -1) return;
            this.entity.DropItem();
            this.Hotbar[this.current_idx] = null;
            this.current_idx = -1;
        }
    }
}
