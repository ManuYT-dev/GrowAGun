using Newtonsoft.Json;
using UnityEngine;

public class Pot: Placables
{
    [Header("Pot Settings")]
    public bool HasSeed;
    public SeedClass placedSeed;

    [JsonIgnore] protected PotScriptable potScriptable;

    #region Inits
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

        if(!IDToPrefab.TryGetPrefab(PrefabID.Pot_hologram, out GameObject HologramPrefab))
        {
            Debug.LogWarning("[w] pot_hologram is null");
            return;
        }

        this.HologramObject = Object.Instantiate(HologramPrefab);
        this.HologramObject.transform.SetParent(this.worldItem.transform);
        this.HologramObject.transform.localPosition = new(0f, 0f, 0f);
        this.HologramObject.gameObject.SetActive(false);
       
        this.originalscale = new Vector3(15f, 15f, 15f);       

        this.potScriptable = itemScriptable as PotScriptable;
        this.placeableAreas = this.potScriptable.mask;
        this.ignoreMask = this.potScriptable.ignoreMask;
    }

    public override void Load(ItemScriptable baseData, WorldItem targetWorldItem = null)
    {
        base.Load(baseData, targetWorldItem);

        if (this.Placed)
            this.PlacePot(this.worldItem, this, this.worldItem.transform.position);
    }
    #endregion
}
