using Newtonsoft.Json;
using UnityEngine;

public class Pot: Placables
{

    [Header("Pot Settigns")]
    public bool HasSeed;
    public bool Placed;
    protected bool Placeable;
    [JsonIgnore] protected PotScriptable potScriptable;

    protected Pot() : base() { }

    public Pot(ItemScriptable itemScriptable) : base(itemScriptable)
    {
        this.Setup(this.worldItem, itemScriptable);
    }

    public Pot(ItemScriptable itemScriptable, WorldItem worldItem) : base(itemScriptable, worldItem)
    {
        this.Setup(worldItem, itemScriptable);
    }

    private void Setup(WorldItem worldItem, ItemScriptable itemScriptable) 
    {
        if (worldItem == null)
        {
            Debug.LogWarning("[w] pot_worlditem is null");
            return;
        }

        Transform potHologramTransform = worldItem.transform.Find("Pot_Hologram");

        if (potHologramTransform == null)
        {
            Debug.LogWarning("[w] pot_hologram component cant be found");
            return;
        }
        this.HologramObject = potHologramTransform.gameObject;

        // ChatGPT: nein wie erstelle ich ein Material im code
        // new Material(Shader.Find("Standard"))
        this.redMaterial = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        this.greenMaterial = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        this.redMaterial.color = Color.red;
        this.greenMaterial.color = Color.green;
        // ChatGPT Ende
        this.potScriptable = itemScriptable as PotScriptable;
        this.placeableAreas = this.potScriptable.mask;
    }
}
