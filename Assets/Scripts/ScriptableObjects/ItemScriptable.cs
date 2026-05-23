using UnityEngine;

[CreateAssetMenu(fileName = "ItemScriptable", menuName = "Inventory/ItemScriptable")]
public class ItemScriptable : ScriptableObject
{
    [Header("Static Info")]
    public itemIDs itemID;
    public string itemName;
    public Sprite itemIcon;

    [Header("World Info")]
    public GameObject itemPrefab;

    [Header("Inventory Info")]
    public int maxStackSize;
    public int Price;
    public bool isStackable;
    public bool canBeDropped;

}


