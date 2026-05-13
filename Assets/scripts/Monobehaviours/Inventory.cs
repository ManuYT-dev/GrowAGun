using System;
using System.Linq;
using UnityEngine;

public class Inventory: MonoBehaviour
{
    [SerializeField] public int HotbarSlots = 8;
    [SerializeField] public bool CreateInventoryLocation = false;
    [SerializeReference] private Item[] Hotbar;
    [SerializeField] private Transform ItemLocation;
    [SerializeField] private Entity entity;
    [SerializeField] private int currentIdx;

    private bool Instantiated = false;
    protected void Start()
    {
        if (!this.Instantiated)
        {
            this.Instantiate(this.HotbarSlots, this.CreateInventoryLocation);
        }

        Transform _ = this.transform.Find("Inventory");
        if (_ != null)
        {
            this.ItemLocation = _;
        }
        this.TryGetComponent(out this.entity);
        this.AddItem(new Weapon());
    }

    protected void Update()
    {
        this.KeyHandler();
    }

    public void Instantiate(int HotbarSlots, bool CreateInventoryLocation = false)
    {
        this.Hotbar = new Item[HotbarSlots];
        Array.Clear(this.Hotbar, 0, this.HotbarSlots);

        if (CreateInventoryLocation && this.gameObject.transform.Find("Inventory") == null)
        {
            GameObject itemlocation = new("Inventory");
            itemlocation.transform.parent = this.gameObject.transform;
            this.ItemLocation = itemlocation.transform;
        }

        this.Instantiated = true;
    }

    public void AddItem(Item newItem)
    {
        for (int i = 0; i < this.Hotbar.Length; i++)
        {
            if (this.Hotbar[i] == null)
            {
                if (this.ItemLocation != null)
                    newItem.worldItem.transform.parent = this.ItemLocation;
                this.Hotbar[i] = newItem;
                newItem.worldItem.UnEquip();
                break;
            }
        }
    }

    public void EquipItem(int idx)
    {
        if (this.TryGetComponent(out Entity entity))
        {
            WorldItem CurItem = this.entity.CurrentItem;
            if (CurItem != null)
            {
                CurItem.UnEquip();
                if (this.ItemLocation != null) CurItem.transform.parent = this.ItemLocation;
                else CurItem.transform.parent = null;
            }
            if (this.Hotbar[idx] == null) return;
            entity.HoldItem(this.Hotbar[idx].worldItem);
            this.currentIdx = idx;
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
            if (this.currentIdx == -1) return;
            this.entity.DropItem();
            this.Hotbar[this.currentIdx] = null;
            this.currentIdx = -1;
        }
    }
}
