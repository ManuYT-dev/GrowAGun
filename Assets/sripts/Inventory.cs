using System;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.Progress;

public class Inventory : MonoBehaviour
{
    [SerializeField] private Item[] items = new Item[8];
    [SerializeField] private Transform ItemLocation;
    [SerializeField] private Entity entity;

    public void Start()
    {
        Transform _ = this.transform.Find("Inventory").transform;
        print(_.gameObject);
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
                Debug.Log("Item zum Inventar hinzugefügt: " + newItem.name);
                break;
            }
        }
    }

    public void EquipItem(int idx)
    {
        if (this.TryGetComponent<Entity>(out var entity))
        {
            if (this.entity.currentItem != null)
            {
                this.entity.currentItem.UnEquip();
                this.entity.currentItem.transform.parent = ItemLocation;
            }
            entity.HoldItem(this.items[idx]);
        }
    }

    public void keyHandler()
    {
        if (Input.GetButton("Slot1"))
        {
            print("Slot1");
            this.EquipItem(0);
        }
        if (Input.GetButton("Slot2"))
        {
            print("Slot2");
            this.EquipItem(1);
        }
        if (Input.GetButton("Drop"))
        {
            this.entity.DropItem();
        }
    }
}
