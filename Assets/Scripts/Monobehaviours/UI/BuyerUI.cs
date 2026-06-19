using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem.XInput;

public class BuyerUI : MonoBehaviour
{

    #region Variables without Properties

    [Header("Inventories")]
    public Inventory inventoryPlayer;
    public Inventory inventoryBuyer;    

    [Header("Inventory UI")]
    public GameObject slotPrefab;
    public Transform hotbarUIParent;
    public Transform mainInvUIParent;
    public GameObject draggableItemPrefab;
    public TextMeshProUGUI PriceSum;

    [Header("Data")]
    public bool opened = false;
    public bool updated = false;
    private int sellprice = 0;
    #endregion

    #region Base Unity Functions
    private void Awake()
    {
        this.inventoryPlayer = new();

        this.inventoryBuyer = this.gameObject.AddComponent<Inventory>();
        this.inventoryBuyer.Instantiate(0, 28, this.slotPrefab, this.hotbarUIParent, this.mainInvUIParent, this.draggableItemPrefab, true);
    }

    private void Update()
    {
        if (opened)
        {
            sellprice = 0;
            foreach (Item item in inventoryBuyer.MainInventory)
            {
                if (item != null)
                    sellprice += item.Price;
            }
            PriceSum.text = $"${sellprice}";
        }
    }
    #endregion

    #region public Functions
    public void Sell()
    {
        ReturnItems(false);
        Player.Money += sellprice;

        DeleteItems(this.inventoryBuyer);
    }

    public void ReturnItems(bool everything)
    {
        int idx = 0;
        foreach (Item item in this.inventoryBuyer.MainInventory)
        {
            if (item != null && everything)
            {
                this.inventoryPlayer.AddItem(item);
                this.inventoryBuyer.RemoveItemFromSlot(false, idx, false, false);
            }
            else if (item != null && !IDToScriptable.GetObject(item.ScriptableID).sellable)
            {
                this.inventoryPlayer.AddItem(item);
                this.inventoryBuyer.RemoveItemFromSlot(false, idx, false, false);
            }
            idx++;
        }
    }
    #endregion

    #region private Functions
    private void DeleteItems(Inventory inventory)
    {
        int idx = 0;
        foreach (Item item in inventory.MainInventory)
        {
            if (item != null && !IDToScriptable.GetObject(item.ScriptableID).sellable)
            {
                inventory.RemoveItemFromSlot(false, idx, false, false);
            }
            idx++;
        }
    }
    #endregion
}
