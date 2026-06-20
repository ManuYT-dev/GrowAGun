using Newtonsoft.Json;
using UnityEngine;

[System.Serializable]
public class Pot: Placables
{
    [Header("Pot Settings")]
    [JsonIgnore] public bool HasSeed => this.PlantedSeed != null;
    [SerializeReference] public SeedClass PlantedSeed;

    #region Inits
    protected Pot() : base() { }

    public Pot(ItemScriptable itemScriptable) : base(itemScriptable)
    {
        this.Setup(itemScriptable, this.worldItem);
    }

    public Pot(ItemScriptable itemScriptable, WorldItem worldItem) : base(itemScriptable, worldItem)
    {
        this.Setup(itemScriptable, worldItem);
    }

    private void Setup(ItemScriptable itemScriptable, WorldItem worldItem) 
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

        PotScriptable potScriptable = itemScriptable as PotScriptable;
        this.placeableAreas = potScriptable.mask;
        this.ignoreMask = potScriptable.ignoreMask;
    }
    #endregion

    public override void Load(ItemScriptable baseData, WorldItem targetWorldItem = null)
    {
        base.Load(baseData, targetWorldItem);
        this.Setup(baseData, this.worldItem);

        if (this.Placed)
        {
            this.PlacePlaceable(this.worldItem, this, this.worldItem.transform.position);

            if (this.PlantedSeed != null)
            {
                this.worldItem.Pickupable = false;
                this.worldItem.HideText();

                this.PlantedSeed.potclass = this;
                this.PlantedSeed.potworlditem = this.worldItem;
                this.PlantedSeed.Load(IDToScriptable.GetObject(this.PlantedSeed.ScriptableID));

                if (this.PlantedSeed.worldItem != null)
                {
                    this.PlantedSeed.worldItem.transform.SetPositionAndRotation(
                        new Vector3(this.worldItem.transform.position.x, this.worldItem.transform.position.y + 0.174003f, this.worldItem.transform.position.z),
                        Quaternion.identity);
                }
            }
        }
    }
}
