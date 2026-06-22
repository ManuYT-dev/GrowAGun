using UnityEngine;
using Newtonsoft.Json;

[System.Serializable]
public class Attachment: Item
{
    [Header("Attachment Settings")]
    [JsonIgnore] public bool IsEquiped = false;
    [JsonIgnore] public AttachmentScriptable attachmentScriptable;

    [JsonIgnore] public AttachmentType attachmentType => this.attachmentScriptable.Type;
    [JsonIgnore] public float shootIntervalMultiplier => this.attachmentScriptable.shootIntervalMultiplier;
    [JsonIgnore] public float damageMultiplier => this.attachmentScriptable.damageMultiplier;
    [JsonIgnore] public float aimDistanceZ => this.attachmentScriptable.aimDistanceZ;
    [JsonIgnore] public float scopeFOV => this.attachmentScriptable.scopeFOV;
    [JsonIgnore] private SightBehavior sightBehaviour;

    public Attachment()
    {

    }

    public Attachment(AttachmentScriptable attachmentScriptable) : base(attachmentScriptable)
    {
        this.Instantiate(attachmentScriptable);
    }

    public Attachment(AttachmentScriptable attachmentScriptable, WorldItem worldItem): base(attachmentScriptable, worldItem)
    {
        this.Instantiate(attachmentScriptable);
    }

    private void Instantiate(AttachmentScriptable attachmentScriptable)
    {
        this.attachmentScriptable = attachmentScriptable;

        if (this.worldItem != null && this.worldItem.transform != null)
        {
            this.sightBehaviour = this.worldItem.transform.GetComponentInChildren<SightBehavior>();
        }
    }

    public void SetActiveCamera(bool active)
    {
        if (this.sightBehaviour != null)
        {
            this.sightBehaviour.ToggleScope(active);
        }
    }

    public override void Load(ItemScriptable baseData, WorldItem targetWorldItem = null)
    {
        base.Load(baseData, targetWorldItem);

        if (baseData is AttachmentScriptable attachmentScriptable)
        {
            this.Instantiate(attachmentScriptable);
        }
    }
}
