using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[RequireComponent(typeof(SphereCollider))]

public class MerchantClass : Interactable
{
    [Header("MerchantClass")]

    public GameObject UIPage;   
    public MerchantScriptable merchantScriptable;
    protected int selectedSection;
    protected Sections[] buyables;
    private bool showingFunds = false;
    private bool changePos = true;
    private Inventory? inventory;
    private SphereCollider capsuleCollider;

    public void SelectSection(int section)
    {
        if (section > this.buyables.Length)
        {
            Debug.LogWarning("[w] Selected a Section that doesn't exist.");
            return;
        }

        this.selectedSection = section;
    }

    public void SelectItem(int itemslot) 
    {
        try
        {
            this.TryBuyItem(itemslot);
        }
        catch
        {
            Debug.LogWarning("[w] Tried to select an Item thats not implemented yet");
        }
    }

    public void TryBuyItem(int itemslot)
    {
        ItemScriptable itemScriptable = new ItemScriptable();
        try
        {
            itemScriptable = this.buyables[this.selectedSection].Section[itemslot];
        }
        catch
        {
            Debug.LogWarning("[w] Tried to select an Item thats not implemented yet");
            return ;
        }

        if (itemScriptable != null && itemScriptable.Price <= GlobalVariables.Instance.Money)
        {
            WorldItem selectedbuyable = Instantiate(itemScriptable.itemPrefab).GetComponent<WorldItem>();

            // Force create ItemData so that we can use it
            Item ItemData = IDToClass.CreateItem(selectedbuyable.ScriptableID, selectedbuyable);
            selectedbuyable.Initialize(ItemData);

            GlobalVariables.Instance.Money -= selectedbuyable.ItemData.Price;
            this.inventory.AddItem(selectedbuyable.ItemData);
        }
        else
        {
            if (!this.showingFunds)
                GlobalVariables.Instance.gameManager.StartCoroutine(this.showInsufficientFunds());
        }         
    }

    protected override void Update()
    {
        base.Update();
        if (this.changePos)
        {
            GlobalVariables.Instance.gameManager.StartCoroutine(this.ChangePosition());
        }
    }

    public override void Start()
    {
        base.Start();

        // copied from Item
        string keyboardKey = InputHandler.Items.Interact.GetBindingDisplayString(
        0,
        "Keyboard&Mouse"
        );
        //
        this.buyables = this.merchantScriptable.ItemsInSections;
        this.InteractionText = $"press {keyboardKey} to open shop";

        this.capsuleCollider = this.gameObject.GetComponent<SphereCollider>();
        this.capsuleCollider.isTrigger = true;
        this.capsuleCollider.radius = 4;
    }

    protected override void Interact(Entity interactingEntity)
    {
        GlobalVariables.Instance.InUI = true;

        this.inventory = interactingEntity.gameObject.GetComponent<Inventory>();
        this.buyables = this.merchantScriptable.ItemsInSections;
        this.capsuleCollider.enabled = true;

        showUI();      

        this.gameObject.AddComponent<SphereCollider>();
        this.gameObject.GetComponents<SphereCollider>()[1].radius = 15f;
        this.gameObject.GetComponents<SphereCollider>()[1].isTrigger = true;

        Debug.Log("[i] Interacting with Merchant");
    }

    private IEnumerator ChangePosition()
    {
        this.merchantScriptable.NewPosition();
        this.transform.localPosition = this.merchantScriptable.currentPosition;
        this.changePos = false;

        yield return new WaitForSeconds(this.merchantScriptable.staytimer * 60f);      
        
        this.changePos = true;
    }

    private void showUI()
    {
        InputHandler.General.MenuClose.performed += OnClose;
        UIPage.SetActive(true);

        Debug.Log("[i] Showing UI");
    }

    private void OnClose(InputAction.CallbackContext callback)
    {       
        hideUI();
    }

    private void hideUI()
    {
        InputHandler.General.MenuClose.performed -= OnClose;
        UIPage.SetActive(false);

        GlobalVariables.Instance.InUI = false;

        Debug.Log("[i] Hiding UI");
    }

    private IEnumerator showInsufficientFunds(float time = 3f)
    {
        Debug.Log("[i] Showing InsufficientFunds");
        this.showingFunds = true;

        Transform insufficientfundsTransform = UIPage.transform.Find("InsufficientFunds");
        TMP_Text text = insufficientfundsTransform.GetComponent<TMP_Text>();
        insufficientfundsTransform.gameObject.SetActive(true);
        
        Color color = text.color;
        color.a = 1f;
        text.color = color;

        float timePassed = 0f;

        while (timePassed < time)
        {
            timePassed += Time.deltaTime;

            float alpha = 1f - (timePassed / time);
            color.a = alpha;
            text.color = color;

            yield return null;
        }

        color.a = 0f;
        text.color = color;

        insufficientfundsTransform.gameObject.SetActive(false);

        this.showingFunds = false;
        Debug.Log("[i] Stoped showing InsufficientFunds");
    }

    private void OnTriggerExit(Collider other)
    {
        SphereCollider capsuleCollider = this.gameObject.GetComponent<SphereCollider>();
        capsuleCollider.enabled = false;

        SphereCollider[] colliders = this.gameObject.GetComponents<SphereCollider>();
        if (2 <= colliders.Length)
            Destroy(colliders[1]);

        hideUI();
    }

}
