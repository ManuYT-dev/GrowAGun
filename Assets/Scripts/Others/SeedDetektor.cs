using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[System.Serializable]
public class SeedDetektor: Item
{
    [Header("SeedDetektor Settings")]
    [SerializeReference] private float Distance;
    [SerializeReference] private Vector3 CurrentSeedLocation;
    [SerializeReference] private GroundSeed NearestSeed;

    protected SeedDetektor() : base() { }

    public SeedDetektor(ItemScriptable itemScriptable) : base(itemScriptable)
    {
        this.Setup(itemScriptable);
    }

    public SeedDetektor(ItemScriptable itemScriptable, WorldItem worldItem) : base(itemScriptable, worldItem)
    {
        this.Setup(itemScriptable);
    }

    private void Setup(ItemScriptable itemScriptable)
    {
        
    }

    protected override void OnUpdate()
    {
        base.OnUpdate();
        this.FindNewSeed();
    }

    private void FindNewSeed()
    {
        this.NearestSeed = GlobalVariables.Instance.GroundSeeds
            .OrderBy(seed => Vector3.Distance(seed.transform.position, this.worldItem.transform.position))
            .FirstOrDefault();

        if (this.NearestSeed != null)
        {
            this.CurrentSeedLocation = NearestSeed.transform.position;
            this.Distance = Vector3.Distance(this.CurrentSeedLocation, this.worldItem.transform.position);
        }
        else
        {
            Debug.LogWarning("[w] No seed found, is the list empty?");
            return;
        }
    }
}
