using TMPro;
using UnityEngine;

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

    [Header("Frontend Data")]
    public bool opened = false;
    public bool updated = false;
    private int sellprice = 0;

    [Header("Backend Data")]
    [HideInInspector] public Player player;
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
        if (this.opened)
        {
            this.sellprice = 0;
            foreach (Item item in inventoryBuyer.MainInventory)
            {
                if (item != null && IDToScriptable.GetObject(item.ScriptableID).sellable)
                    this.sellprice += item.Price;
            }
            this.PriceSum.text = $"${sellprice}";
        }
    }
    #endregion
    
    #region public Functions
    public void Sell()
    {
        this.ReturnItems(false);
        this.Update();
        
        this.player.Money += this.sellprice;
        this.DeleteItems(this.inventoryBuyer);

        Debug.Log("Everything sold in Buyer");
    }

    public void ReturnItems(bool everything)
    {
        int idx = 0;

        foreach (Item item in this.inventoryBuyer.MainInventory)
        {
            if (item != null && everything)
            {
                this.inventoryPlayer.AddItem(item);
                this.inventoryBuyer.RemoveItemFromSlot(false, idx, false);
            }
            else if (item != null && !IDToScriptable.GetObject(item.ScriptableID).sellable)
            {
                this.inventoryPlayer.AddItem(item);
                this.inventoryBuyer.RemoveItemFromSlot(false, idx, false);
            }

            idx++;
        }
        if (everything)
            Debug.Log("Every item returned to player");
        else
            Debug.Log("Unsellable items returned to player");
    }
    #endregion

    #region private Functions
    private void DeleteItems(Inventory inventory)
    {
        int idx = 0;

        foreach (Item item in inventory.MainInventory)
        {
            if (item != null)
            {
                inventory.RemoveItemFromSlot(false, idx, true);
                this.player.ASP += 1;
            }

            idx++;
        }
        Debug.Log($"Deleted every item in inventory: \"{inventory.ToString()}\"");
    }
    #endregion
}
