using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.Progress;

public class Inventory : MonoBehaviour
{
    [SerializeField] private List<Item> _items = new List<Item>();

    public void AddItem(Item newItem)
    {
        _items.Add(newItem);
        Debug.Log("Item zum Inventar hinzugefügt: " + newItem.name);
        EquipItem(0);
    }

    public void EquipItem(int idx)
    {
        this.GetComponent<Entity>().HoldItem(this._items[idx]);
    }
}
