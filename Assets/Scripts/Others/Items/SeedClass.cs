using Newtonsoft.Json;
using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class SeedClass: Item
{
    public bool planted;
    public float growthtime = 180;

    [JsonProperty] private int stage = 0;

    [JsonIgnore] protected GameObject Gun;
    [JsonIgnore] protected SeedScriptables seedScriptables;
  
    [JsonIgnore] private Pot potclass;
    [JsonIgnore] private WorldItem potworlditem;
    [JsonIgnore] private List<Transform> children; 

    protected SeedClass() : base() { }

    public SeedClass(ItemScriptable itemScriptable) : base(itemScriptable)
    {
        this.Setup(this.worldItem, itemScriptable);
    }

    public SeedClass(ItemScriptable itemScriptable, WorldItem worldItem) : base(itemScriptable, worldItem)
    {
        this.Setup(worldItem, itemScriptable);
    }

    private void Setup(WorldItem worlditem, ItemScriptable itemscriptable)
    {
        if (worldItem == null)
        {
            Debug.LogWarning("[w] worlditem is null");
            return;
        }

        this.worldItem.EventUpdate += TryPlant;
        
        this.seedScriptables = itemscriptable as SeedScriptables;
        this.growthtime = seedScriptables.Growthtime;
        this.Gun = seedScriptables.Weapon;

        children = new List<Transform>();
        foreach (Transform child in this.worldItem.transform)
        {
            children.Add(child);
        }
        if (this.planted)
            GlobalVariables.Instance.gameManager.StartCoroutine(this.GrowthTick());
    }

    public void TryPlant()
    {
        if (this.worldItem.IsEquipped && !planted)
        {
            Ray ray = new(GlobalVariables.Instance.CurrentCamera.transform.position, GlobalVariables.Instance.CurrentCamera.transform.forward);

            if (Physics.Raycast(ray, out RaycastHit hit, 5f, ~0, QueryTriggerInteraction.Ignore))
            {
                if (hit.collider.gameObject.tag == "Pot")
                {
                    Debug.Log("[i] Looking at Pot");
                    this.potworlditem = hit.collider.GetComponent<WorldItem>();
                    this.potclass = potworlditem.ItemData as Pot;

                    if (!this.potclass.HasSeed && this.potclass.Placed)
                    {
                        InputHandler.Items.Primary.performed -= GiveToPot;
                        InputHandler.Items.Primary.performed += GiveToPot;
                    }
                }
            }
            else
            {
                this.potworlditem = null;
                this.potclass = null;
                InputHandler.Items.Primary.performed -= GiveToPot;
            }
        }            
    }

    private IEnumerator GrowthTick()
    {
        while (this.stage < 3)
        {
            yield return new WaitForSeconds(growthtime / 3);
            Grow();
        } 
    }

    public void Grow()
    {
        stage++;
        if (stage == 3)
        {
            Harvest();
        }
        else
        {
            children[stage - 1].transform.gameObject.SetActive(false);
            children[stage].transform.gameObject.SetActive(true);
        }
    }

    public void Harvest()
    {
        if (planted)
        {
          
            GameObject weapon = UnityEngine.Object.Instantiate(this.Gun);
            weapon.transform.SetPositionAndRotation(this.worldItem.transform.position, this.worldItem.transform.rotation);

            UnityEngine.Object.Destroy(this.worldItem.gameObject);

            this.planted = false;
            this.stage = 0;
            this.potworlditem.Pickupable = true;
            this.potclass.HasSeed = false;
            this.worldItem.EventUpdate -= TryPlant;
        }
    }

    public void GiveToPot(InputAction.CallbackContext callbackContext)
    {
        this.ItemInventory.RemoveCurrentItem();

        this.worldItem.transform.position = new(this.potworlditem.transform.position.x, this.potworlditem.transform.position.y + 0.174003f, this.potworlditem.transform.position.z);
        this.worldItem.transform.SetParent(this.potworlditem.transform);

        GlobalVariables.Instance.gameManager.StartCoroutine(this.GrowthTick());

        this.potclass.HasSeed = true;
        this.planted = true;
        this.worldItem.Pickupable = false;
        this.worldItem.gameObject.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezeAll;

        this.potworlditem.Pickupable = false;
        this.potworlditem.HideText();

        InputHandler.Items.Primary.performed -= GiveToPot;
    }
}
