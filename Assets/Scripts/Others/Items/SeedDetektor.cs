using System.Linq;
using UnityEngine;

[System.Serializable]
public class SeedDetektor: Item
{
    [Header("SeedDetektor Settings")]
    [SerializeField] private float stageIncrease = 10f; // After what distance it increases the circles
    [SerializeField] private float Distance;
    [SerializeReference] private Vector3 CurrentSeedLocation;
    [SerializeReference] private GroundSeed NearestSeed;
    [SerializeReference] private SeedDetektorScriptable seedDetektorScriptable;
    private int _totalStages = 5; // hardcoded

    private int CurrentStage
    {
        get
        {
            float dist = Mathf.Clamp(this.Distance, 0, stageIncrease * this._totalStages);
            int stage = this._totalStages - Mathf.FloorToInt(dist / this.stageIncrease);
            return this.Distance > 100 || this.Distance == -1 ? 0 : stage;
        }
    }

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
        if (this.ScriptableID == scriptableID.Null)
        {
            Debug.LogWarning("[w] ScriptableID for SeedDetektor was never set");
            return;
        }

        this.seedDetektorScriptable = itemScriptable as SeedDetektorScriptable;

        if (this.seedDetektorScriptable == null)
        {
            Debug.LogWarning("[w] SeedDetektorScriptable is null");
            return;
        }

        this.seedDetektorScriptable.CreateUI();

        this.worldItem.EventEquip += _ => this.seedDetektorScriptable.SetUIVisibility(true);
        this.worldItem.EventUnEquip += () => this.seedDetektorScriptable.SetUIVisibility(false);
        this.worldItem.EventDrop += () => this.seedDetektorScriptable.SetUIVisibility(false);
    }

    public override void Load(ItemScriptable baseData, WorldItem targetWorldItem = null)
    {
        base.Load(baseData, targetWorldItem);
        this.Setup(baseData);
    }

    protected override void OnUpdate()
    {
        base.OnUpdate();
        this.FindNewSeed();
        if (this.seedDetektorScriptable != null)
            this.seedDetektorScriptable.UpdateDotDesigns(this.CurrentStage);
        Debug.Log(this.CurrentStage);
    }

    private void FindNewSeed()
    {
        if (this.ItemInventory == null)
            return;

        this.NearestSeed = GlobalVariables.Instance.GroundSeeds
            .OrderBy(seed => Vector3.Distance(seed.transform.position, this.ItemInventory.transform.position))
            .FirstOrDefault();

        if (this.NearestSeed != null)
        {
            this.CurrentSeedLocation = NearestSeed.transform.position;
            this.Distance = Vector3.Distance(this.CurrentSeedLocation, this.ItemInventory.transform.position);
        }
        else
        {
            this.CurrentSeedLocation = Vector3.zero;
            this.Distance = -1;
            Debug.LogWarning("[w] No seed found, is the list empty?");
            return;
        }
    }
}
