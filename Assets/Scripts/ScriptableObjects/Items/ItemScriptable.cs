using UnityEngine;

[CreateAssetMenu(fileName = "ItemScriptable", menuName = "Inventory/ItemScriptable")]
public class ItemScriptable : ScriptableObject
{
    [Header("Static Info")]
    public scriptableID ScriptableID = scriptableID.Null;
    public ItemType itemType;
    public string itemName = "";
    public Sprite itemIcon;

    [Header("World Info")]
    public GameObject itemPrefab;

    [Header("Inventory Info")]
    public int maxStackSize = 1;
    public bool sellable;
    public int Price;
    public bool isStackable = false;
    public bool canBeDropped = true;
}
