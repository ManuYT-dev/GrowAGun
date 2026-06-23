using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.InputSystem;

[System.Serializable]
public class Placables: Item
{
    #region Variables
    [Header("Placeable Settings")]
    public bool Placed;

    [JsonIgnore] protected bool Placable;
    [JsonIgnore] protected LayerMask placeableAreas;
    [JsonIgnore] protected LayerMask ignoreMask;
    [JsonIgnore] protected GameObject HologramObject;
    [JsonIgnore] protected Vector3 originalscale;
    [JsonIgnore] protected Vector3 handScale;

    [JsonIgnore] private Material redMaterial;
    [JsonIgnore] private Material greenMaterial;
    #endregion

    #region Inits
    protected Placables() : base() { }

    public Placables(ItemScriptable itemScriptable) : base(itemScriptable)
    {
        Setup();
    }

    public Placables(ItemScriptable itemScriptable, WorldItem worldItem) : base(itemScriptable, worldItem)
    {
        Setup();
    }

    private void Setup()
    {
        InputHandler.Items.Primary.performed += this.PrimaryPressed;

        // ChatGPT: nein wie erstelle ich ein Material im code
        this.redMaterial = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        this.greenMaterial = new Material(Shader.Find("Universal Render Pipeline/Lit"));

        this.redMaterial.color = new Color32(255, 0, 0, 120);
        this.greenMaterial.color = new Color32(0, 255, 0, 120);
        // ChatGPT Ende

        this.worldItem.EventDrop += () => 
        { 
            this.worldItem.GetComponent<MeshRenderer>().enabled = true;
            this.worldItem.GetComponent<MeshCollider>().enabled = true;
            this.HologramObject.SetActive(false);
            this.worldItem.transform.localScale = this.originalscale;         
        };

        this.worldItem.EventEquip += _ => 
        {
            this.Placed = false;
            Vector3 HandScale = this.worldItem.transform.parent.transform.localScale;
            this.handScale = new Vector3(30f / HandScale.x, 30f / HandScale.y, 30f / HandScale.z);
            this.worldItem.transform.localScale = this.handScale;
        };
    }
    #endregion

    #region Objects
    public void HologramPreview()
    {
        // ChatGPT: ja aber ich meine wenn es den Layer Mask nicht hittet aber trotzdem ein Gameobject hitte4t

        Vector3 screenCenter = new Vector3(Screen.width / 2f, Screen.height / 2f, 0f);
        Ray ray = GlobalVariables.Instance.CurrentCamera.ScreenPointToRay(screenCenter);

        int hitMask = ~this.ignoreMask.value;

        if (Physics.Raycast(ray, out RaycastHit hit, 10f, hitMask, QueryTriggerInteraction.Ignore))
        {
            Debug.Log("Raycast hit: " + hit.collider.name + " | Layer: " + LayerMask.LayerToName(hit.collider.gameObject.layer));
            this.worldItem.gameObject.GetComponent<MeshRenderer>().enabled = false;
            this.HologramObject.SetActive(true);

            Vector3 point = hit.point;
            GameObject hitObject = hit.collider.gameObject;

            this.HologramObject.transform.rotation = Quaternion.identity;
            this.HologramObject.transform.localScale = Vector3.one;

            bool isInMask = (placeableAreas.value & (1 << hitObject.layer)) != 0;

            // ChatGPT Ende
            if (isInMask)
            {
                this.Placable = true;
                this.HologramObject.gameObject.GetComponent<MeshRenderer>().materials[0].color = this.greenMaterial.color;
                this.HologramObject.gameObject.GetComponent<MeshRenderer>().materials[1].color = this.greenMaterial.color;
            }
            else
            {
                this.Placable = false;
                this.HologramObject.gameObject.GetComponent<MeshRenderer>().materials[0].color = this.redMaterial.color;
                this.HologramObject.gameObject.GetComponent<MeshRenderer>().materials[1].color = this.redMaterial.color;
            }

            float ySize = HologramObject.GetComponent<Renderer>().bounds.size.y;
            this.HologramObject.transform.position = point;
        }
        else
        {
            this.worldItem.gameObject.GetComponent<MeshRenderer>().enabled = true;
            this.HologramObject.SetActive(false);
        }           
    }
    
    public void TryPlaceObject()
    {
        Vector3 screenCenter = new Vector3(Screen.width / 2f, Screen.height / 2f, 0f);
        Ray ray = GlobalVariables.Instance.CurrentCamera.ScreenPointToRay(screenCenter);

        int hitMask = ~this.ignoreMask.value;

        if (Physics.Raycast(ray, out RaycastHit hit, 10f, hitMask, QueryTriggerInteraction.Ignore))
        {
            Vector3 point = hit.point;
            GameObject hitObject = hit.collider.gameObject;

            Placables placedPlacable = null;
            WorldItem placedWorldItem = null;

            bool isEmpty = this.ItemInventory.RemoveItemFromSlot(true, this.ItemInventory.currentIDX, false);

            if (!isEmpty)
            {
                GameObject placeable = Object.Instantiate(this.ItemPrefab, point, Quaternion.identity);
                placedWorldItem = placeable.GetComponent<WorldItem>();

                if (placedWorldItem == null)
                {
                    Debug.LogError("[e] The Placable has no WorldItem");
                    return;
                }

                placedWorldItem.CreateItemData();

                if (placedWorldItem.ItemData is Placables temp)
                {
                    placedPlacable = temp;
                }

                if (placedPlacable == null)
                {
                    Debug.LogError("[e] The Placable has no ItemData");
                    return;
                }
            }
            else
            {
                placedPlacable = this;
                placedWorldItem = this.worldItem;
            }
            
            this.PlacePlaceable(placedWorldItem, placedPlacable, point);
        }
    }

    protected void PlacePlaceable(WorldItem worldItem, Placables placables, Vector3 position, Transform Parent = null)
    {
        worldItem.transform.SetParent(Parent);
        worldItem.transform.SetPositionAndRotation(position, Quaternion.identity);
        worldItem.transform.localScale = this.originalscale;

        worldItem.IsOnGround = true;
        placables.Placed = true;

        worldItem.gameObject.SetActive(true);
        worldItem.gameObject.GetComponent<MeshRenderer>().enabled = true;
        worldItem.GetComponent<MeshCollider>().enabled = true;

        placables.HologramObject.SetActive(false);

        worldItem.gameObject.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezeAll;

        worldItem.HideText();
    }
    #endregion

    #region Overrides
    public override void Load(ItemScriptable baseData, WorldItem targetWorldItem = null)
    {
        base.Load(baseData, targetWorldItem);
        this.Setup();
    }

    protected override void OnUpdate()
    {
        if (this.worldItem.IsEquipped)
        {
            this.worldItem.GetComponent<MeshCollider>().enabled = false;
            this.worldItem.transform.rotation = Quaternion.identity;
            this.worldItem.transform.localScale = this.handScale;

            this.HologramPreview();
        }
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        InputHandler.Items.Primary.performed -= this.PrimaryPressed;
    }
    #endregion
    
    private void PrimaryPressed(InputAction.CallbackContext callbackContext)
    {
        if (this.worldItem.IsEquipped && this.Placable)
            this.TryPlaceObject();
    }
}
