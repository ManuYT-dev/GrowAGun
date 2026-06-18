using Newtonsoft.Json;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class SeedClass: Item
{
    public bool planted;
    public float growthtime = 180;

    [JsonProperty] private int stage = 0;

    [JsonIgnore] protected GameObject GunPrefab;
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
        this.GunPrefab = seedScriptables.Weapon;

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
          
            GameObject weapon = Object.Instantiate(this.GunPrefab);
            weapon.transform.SetPositionAndRotation(this.worldItem.transform.position, this.worldItem.transform.rotation);

            Object.Destroy(this.worldItem.gameObject);

            this.planted = false;
            this.stage = 0;
            this.potworlditem.Pickupable = true;
            this.potclass.HasSeed = false;
            this.worldItem.EventUpdate -= TryPlant;
        }
    }

    public void GiveToPot(InputAction.CallbackContext callbackContext)
    {
        bool isEmpty = this.ItemInventory.RemoveItemFromSlot(true, this.ItemInventory.currentIDX, false);

        SeedClass plantedSeed = null;
        WorldItem plantedWorldItem = null;

        if (!isEmpty)
        {
            GameObject seed = Object.Instantiate(this.ItemPrefab);
            plantedWorldItem = seed.GetComponent<WorldItem>();

            if (plantedWorldItem == null)
            {
                Debug.LogError("[e] The seed has no WorldItem");
                return;
            }

            plantedWorldItem.CreateItemData();

            if (plantedWorldItem.ItemData is SeedClass temp)
            {
                plantedSeed = temp;
            }

            if (plantedSeed == null)
            {
                Debug.LogError("[e] The seed has no ItemData");
                return;
            }

            plantedSeed.potworlditem = this.potworlditem;
            plantedSeed.potclass = this.potclass;
        }
        else
        {
            plantedSeed = this;
            plantedWorldItem = this.worldItem;
        }

        plantedWorldItem.transform.SetPositionAndRotation(
                    new Vector3(this.potworlditem.transform.position.x, this.potworlditem.transform.position.y + 0.174003f, this.potworlditem.transform.position.z),
                    Quaternion.identity);
        plantedWorldItem.transform.SetParent(this.potworlditem.transform);

        GlobalVariables.Instance.gameManager.StartCoroutine(plantedSeed.GrowthTick());

        this.potclass.HasSeed = true;
        plantedSeed.planted = true;

        plantedSeed.worldItem.Pickupable = false;
        plantedSeed.worldItem.HideText();
        plantedSeed.worldItem.gameObject.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezeAll;

        this.potworlditem.Pickupable = false;
        this.potworlditem.HideText();

        InputHandler.Items.Primary.performed -= GiveToPot;
    }
}
