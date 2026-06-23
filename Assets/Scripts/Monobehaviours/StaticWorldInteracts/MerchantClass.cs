using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(SphereCollider))]

public class MerchantClass : Interactable
{
    #region Variables
    [Header("MerchantClass")]
    public GameObject UIPage;   
    public MerchantScriptable merchantScriptable;

    protected int selectedSection;
    protected Sections[] buyables;

    private bool showingFunds = false;
    private bool changePos = true;
    private Inventory? inventory;
    private SphereCollider capsuleCollider;
    private Player interactingPlayer;
    #endregion

    #region Unity Functions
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
        this.InteractionText = $"{keyboardKey} to open shop";

        this.capsuleCollider = this.gameObject.GetComponent<SphereCollider>();
        this.capsuleCollider.isTrigger = true;
        this.capsuleCollider.radius = 4;
    }

    protected override void Update()
    {
        base.Update();
        if (!this.merchantScriptable.stationary)
        {
            GlobalVariables.Instance.gameManager.StartCoroutine(this.ChangePosition());
        }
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
    #endregion

    #region ItemSelection
    public void SelectSection(int section)
    {

        if (section > this.buyables.Length)
        {
            Debug.LogWarning("[w] Selected a Section that doesn't exist.");
            return;
        }
        else if (this.merchantScriptable.XpRequirents[section] > this.interactingPlayer.CurrentASPStage)
        {
            Debug.Log("[i] Selected a Section that which needs more asp to unlock.");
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
    #endregion

    #region ItemBuying
    public void TryBuyItem(int itemslot)
    {
        ItemScriptable itemScriptable;
        try
        {
            itemScriptable = this.buyables[this.selectedSection].Section[itemslot];
        }
        catch
        {
            Debug.LogWarning("[w] Tried to select an Item thats not implemented yet");
            return ;
        }

        if (this.interactingPlayer == null)
        {
            Debug.LogError("[e] There is no interactingPlayer selected in the merchant");
            return;
        }
        
        if (itemScriptable != null && itemScriptable.Price <= this.interactingPlayer.Money)
        {
            WorldItem selectedbuyable = Instantiate(itemScriptable.itemPrefab).GetComponent<WorldItem>();

            // Force create ItemData so that we can use it
            Item ItemData = IDToClass.CreateItem(selectedbuyable.ScriptableID, selectedbuyable);
            selectedbuyable.Initialize(ItemData);

            this.interactingPlayer.Money -= selectedbuyable.ItemData.Price;
            this.inventory.AddItem(selectedbuyable.ItemData);
        }
        else
        {
            if (!this.showingFunds)
                GlobalVariables.Instance.gameManager.StartCoroutine(this.showInsufficientFunds());
        }         
    }
    #endregion

    #region Overrides
    protected override void Interact(Entity interactingEntity)
    {
        GlobalVariables.Instance.InUI = true;

        this.interactingPlayer = interactingEntity as Player;

        this.inventory = interactingEntity.gameObject.GetComponent<Inventory>();
        this.buyables = this.merchantScriptable.ItemsInSections;
        this.capsuleCollider.enabled = true;
        if (this.merchantScriptable.ASPLock)
        {
            if (this.interactingPlayer.CurrentASPStage < this.merchantScriptable.XpRequirents[1])
            {
                this.UIPage.transform.Find("T2").gameObject.SetActive(false);
                this.UIPage.transform.Find("T2REQ").gameObject.SetActive(true);
            }
            else
            {
                this.UIPage.transform.Find("T2").gameObject.SetActive(true);
                this.UIPage.transform.Find("T2REQ").gameObject.SetActive(false);
            }

            if (this.interactingPlayer.CurrentASPStage < this.merchantScriptable.XpRequirents[2])
            {
                this.UIPage.transform.Find("T3").gameObject.SetActive(false);
                this.UIPage.transform.Find("T3REQ").gameObject.SetActive(true);
            }
            else
            {
                this.UIPage.transform.Find("T3").gameObject.SetActive(true);
                this.UIPage.transform.Find("T3REQ").gameObject.SetActive(false);
            }
        }        

        this.showUI();      

        this.gameObject.AddComponent<SphereCollider>();
        this.gameObject.GetComponents<SphereCollider>()[1].radius = 15f;
        this.gameObject.GetComponents<SphereCollider>()[1].isTrigger = true;

        Debug.Log("[i] Interacting with Merchant");
    }
    #endregion

    #region UI
    private void OnClose(InputAction.CallbackContext callback)
    {
        this.hideUI();
    }

    private void showUI()
    {
        InputHandler.General.MenuClose.performed += OnClose;
        this.UIPage.SetActive(true);

        Debug.Log("[i] Showing UI");
    }

    private void hideUI()
    {
        InputHandler.General.MenuClose.performed -= OnClose;
        this.UIPage.SetActive(false);

        GlobalVariables.Instance.InUI = false;

        Debug.Log("[i] Hiding UI");
    }
    #endregion

    #region Enumerators
    private IEnumerator ChangePosition()
    {
        this.merchantScriptable.NewPosition();
        this.transform.localPosition = this.merchantScriptable.currentPosition;
        this.changePos = false;

        yield return new WaitForSeconds(this.merchantScriptable.staytimer * 60f);

        this.changePos = true;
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
    #endregion
}
