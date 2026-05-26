using UnityEngine;
using UnityEngine.ProBuilder.Shapes;

public class Placables: Item
{
    protected LayerMask placeableAreas;

    protected GameObject HologramObject;
    private Material redMaterial;
    private Material greenMaterial;

    protected bool placable;
    protected bool placed;

    protected Vector3 originalscale;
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
        InputHandler.Player.Attack.performed += _ => { if (this.worldItem.IsEquipped && this.placable) this.PlaceObject(); };

        // ChatGPT: nein wie erstelle ich ein Material im code
        this.redMaterial = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        this.greenMaterial = new Material(Shader.Find("Universal Render Pipeline/Lit"));

        this.redMaterial.color = Color.red;
        this.greenMaterial.color = Color.green;
        // ChatGPT Ende
    }

    protected override void OnUpdate()
    {
        if (this.worldItem.IsEquipped)
        {
            HologramPreview();
            this.worldItem.GetComponent<MeshCollider>().enabled = false;
        }
            
    }

    public void HologramPreview()
    {
        // ChatGPT: ja aber ich meine wenn es den Layer Mask nicht hittet aber trotzdem ein Gameobject hitte4t

        Vector3 screenCenter = new Vector3(Screen.width / 2f, Screen.height / 2f, 0f);
        Ray ray = GlobalVariables.Instance.CurrentCamera.ScreenPointToRay(screenCenter);

        if (Physics.Raycast(ray, out RaycastHit hit, 10f))
        {
            this.worldItem.gameObject.GetComponent<MeshRenderer>().enabled = false;
            this.HologramObject.SetActive(true);

            Vector3 point = hit.point;
            GameObject hitObject = hit.collider.gameObject;

            this.HologramObject.transform.localRotation = Quaternion.identity;

            bool isInMask = (placeableAreas.value & (1 << hitObject.layer)) != 0;

            // ChatGPT Ende
            if (isInMask)
            {
                placable = true;
                this.HologramObject.gameObject.GetComponent<MeshRenderer>().material.color = greenMaterial.color;
            }
            else
            {               
                placable = false;
                this.HologramObject.gameObject.GetComponent<MeshRenderer>().material.color = redMaterial.color;
            }

            float ySize = HologramObject.GetComponent<Renderer>().bounds.size.y;
            point.y += ySize / 2;
            HologramObject.transform.position = point;
        }
        else
        {
            this.worldItem.gameObject.GetComponent<MeshRenderer>().enabled = true;
            this.HologramObject.SetActive(false);
        }           
    }
    
    public void PlaceObject()
    {
        Vector3 screenCenter = new Vector3(Screen.width / 2f, Screen.height / 2f, 0f);
        Ray ray = GlobalVariables.Instance.CurrentCamera.ScreenPointToRay(screenCenter);

        if (Physics.Raycast(ray, out RaycastHit hit, 10f))
        {
            Vector3 point = hit.point;
            GameObject hitObject = hit.collider.gameObject;  
            
            float ySize = this.worldItem.GetComponent<Renderer>().bounds.size.y;
            point.y += ySize / 2;

            this.ItemInventory.DropFromInventory();

            this.worldItem.transform.position = point;
            this.worldItem.transform.localScale = this.originalscale;
            this.worldItem.gameObject.GetComponent<MeshRenderer>().enabled = true;
            this.worldItem.GetComponent<MeshCollider>().enabled = true;

            this.HologramObject.SetActive(false);

            placed = true;
        }
    }
}
