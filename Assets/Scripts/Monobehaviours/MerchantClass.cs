using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class MerchantClass : Interactable
{
    protected List<List<Item>> buyables;
    protected Item selectedbuyable;
    protected int selectedsection;
    [SerializeReference] protected GameObject UIPage;
    private Inventory? inventory;
    private float timeGoneBy;
    
    public void SelectSection(int section)
    {
        this.selectedsection = section;
    }
    public void SelectItem(int itemslot) 
    {
        this.selectedbuyable = this.buyables[this.selectedsection][itemslot];
    }
    public void TryBuyItem()
    {
        if (selectedbuyable != null && selectedbuyable.Price <= GlobalVariables.Instance.CurrentSpeed)
        {
            GlobalVariables.Instance.Money -= selectedbuyable.Price;
            inventory.AddItem(selectedbuyable);
        }
        else if (selectedbuyable != null && selectedbuyable.Price > GlobalVariables.Instance.CurrentSpeed) 
        {
            showInsufficientFunds();
        }
         
    }

    protected override void Update()
    {
        base.Update();
        //if (UIPage.transform.Find("InsufficientFunds").gameObject.activeSelf)
        //{
        //    timeGoneBy += 1 * Time.deltaTime;
        //    if (timeGoneBy >= 3)
        //    {
        //        timeGoneBy = 0;
        //        UIPage.transform.Find("InsufficientFunds").gameObject.SetActive(false);
        //    }
        //} 
    }
    protected override void Start()
    {
        base.Start();
        // copied from Item
        string keyboardKey = InputHandler.Items.Interact.GetBindingDisplayString(
        0,
        "Keyboard&Mouse"
        );
        //
        this.InteractionText = $"press {keyboardKey} to open shop";
        
    }
    protected override void Interact(Entity interactingEntity)
    {
        this.inventory = interactingEntity.gameObject.GetComponent<Inventory>();
        showUI();
        Debug.Log("[i] Interacting with Merchant");
    }
    private void showUI()
    {
        InputHandler.General.MenuClose.performed += _ => hideUI();
        UIPage.SetActive(true);
        Debug.Log("[i] Showing UI");
    }
    private void hideUI()
    {
        InputHandler.General.MenuClose.performed -= _ => hideUI();
        UIPage.SetActive(false);
        Debug.Log("[i] Hiding UI");
    }
    private void showInsufficientFunds()
    {
        Transform insufficientfundstext = UIPage.transform.Find("InsufficientFunds");
        insufficientfundstext.gameObject.SetActive(true);
        Debug.Log("[i] Showing InsufficientFunds");
    }
}
