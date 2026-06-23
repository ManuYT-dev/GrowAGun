using Newtonsoft.Json;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[System.Serializable]
public class SeedClass: Item
{
    [JsonProperty] public bool Planted;
    [JsonProperty] private int stage = 0;

    [JsonProperty]
    public float CurrentTimePassed
    {
        get
        {
            if (!this.Planted)
            {
                return this.savedTimePassed;
            }

            return this.savedTimePassed + (Time.time - this.sessionStartTime);
        }
        set
        {
            this.savedTimePassed = value;
            this.sessionStartTime = Time.time;
        }
    }

    [JsonIgnore] public float GrowthTime = 180;
    [JsonIgnore] public WorldItem potworlditem;
    [JsonIgnore] public Pot potclass;

    [JsonIgnore] protected GameObject GunPrefab;
    [JsonIgnore] protected SeedScriptables seedScriptables;

    [JsonIgnore] private float savedTimePassed = 0f;
    [JsonIgnore] private float sessionStartTime = 0f;
    [JsonIgnore] private List<Transform> children;
    [JsonIgnore] private Coroutine growthCoroutine;

    #region Inits
    protected SeedClass() : base() { }

    public SeedClass(ItemScriptable itemScriptable) : base(itemScriptable)
    {
        this.Setup(itemScriptable, this.worldItem);
    }

    public SeedClass(ItemScriptable itemScriptable, WorldItem worldItem) : base(itemScriptable, worldItem)
    {
        this.Setup(itemScriptable, worldItem);
    }

    private void Setup(ItemScriptable itemscriptable, WorldItem worlditem)
    {
        if (worldItem == null)
        {
            Debug.LogWarning("[w] worlditem is null");
            return;
        }

        this.worldItem.EventUpdate += TryPlant;
        
        this.seedScriptables = itemscriptable as SeedScriptables;
        this.GrowthTime = seedScriptables.Growthtime;
        this.GunPrefab = seedScriptables.Weapon;

        this.children = new List<Transform>();
        foreach (Transform child in this.worldItem.transform)
        {
            this.children.Add(child);
        }

        if (this.Planted)
        {
            this.StartGrowth();
        }
    }
    #endregion

    #region Planting
    public void TryPlant()
    {
        if (this.worldItem.IsEquipped && !this.Planted)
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

        this.potclass.PlantedSeed = plantedSeed;
        plantedSeed.Planted = true;

        plantedSeed.worldItem.Pickupable = false;
        plantedSeed.worldItem.HideText();
        plantedSeed.worldItem.gameObject.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezeAll;
        plantedSeed.worldItem.gameObject.SetActive(true);

        this.potworlditem.Pickupable = false;
        this.potworlditem.HideText();

        InputHandler.Items.Primary.performed -= GiveToPot;
        plantedSeed.StartGrowth();
    }
    #endregion

    #region Harvesting/Growing
    public void Grow()
    {
        this.stage++;
        if (stage >= 3)
        {
            this.Harvest();
        }
        else
        {
            if (this.stage < this.children.Count && (this.stage - 1) >= 0)
            {
                try
                {
                    this.children[this.stage - 1].transform.gameObject.SetActive(false);
                    this.children[this.stage].transform.gameObject.SetActive(true);
                }
                catch
                {
                    Debug.LogWarning("[w] Transform of seed is already destroyed");
                }
            }
            else
            {
                Debug.LogWarning($"[w] Seed visuals missing for stage {this.stage} on {this.worldItem.name}");
            }
        }
    }

    public void Harvest()
    {
        if (this.Planted)
        {
            GameObject weapon = Object.Instantiate(this.GunPrefab);
            weapon.transform.SetPositionAndRotation(this.worldItem.transform.position, this.worldItem.transform.rotation);

            Object.Destroy(this.worldItem.gameObject);

            this.Planted = false;
            this.stage = 0;

            this.potworlditem.Pickupable = true;
            this.potclass.PlantedSeed = null;

            this.worldItem.EventUpdate -= this.TryPlant;
        }
    }

    private IEnumerator GrowthTick()
    {
        float timePerStage = this.GrowthTime / 3f;
        while (this.stage < 3)
        {
            this.sessionStartTime = Time.time;
            float remainingTime = Mathf.Max(0f, timePerStage - this.CurrentTimePassed);
            yield return new WaitForSeconds(remainingTime);
            this.CurrentTimePassed = 0f;
            this.Grow();
        }
    }

    private void StartGrowth()
    {
        if (this.growthCoroutine != null)
        {
            GlobalVariables.Instance.gameManager.StopCoroutine(this.growthCoroutine);
        }
        this.growthCoroutine = GlobalVariables.Instance.gameManager.StartCoroutine(this.GrowthTick());
    }
    #endregion

    #region Overrides
    public override void Load(ItemScriptable baseData, WorldItem targetWorldItem = null)
    {
        base.Load(baseData, targetWorldItem);
        this.Setup(baseData, this.worldItem);

        if (this.Planted)
        {
            this.worldItem.Pickupable = false;
            this.worldItem.HideText();

            Rigidbody rb = this.worldItem.gameObject.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.constraints = RigidbodyConstraints.FreezeAll;
            }

            for (int i = 0; i < this.children.Count; i++)
            {
                if (i == this.stage)
                {
                    this.children[i].transform.gameObject.SetActive(true);
                }
                else
                {
                    this.children[i].transform.gameObject.SetActive(false);
                }
            }

            InputHandler.Items.Primary.performed -= GiveToPot;
        }

        this.worldItem.EventUpdate -= this.TryPlant;
        this.worldItem.EventUpdate += this.TryPlant;
    }
    #endregion
}
