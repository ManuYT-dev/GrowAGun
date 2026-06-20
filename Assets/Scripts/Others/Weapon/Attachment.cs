using UnityEngine;
using Newtonsoft.Json;

[System.Serializable]
public class Attachment: Item
{
    [Header("Attachment Settings")]
    [JsonIgnore] public bool IsEquiped = false;
    [JsonIgnore] public AttachmentScriptable attachmentScriptable;

    [JsonIgnore] public AttachmentType attachmentType => attachmentScriptable.Type;
    [JsonIgnore] public float shootIntervalMultiplier => attachmentScriptable.shootIntervalMultiplier;
    [JsonIgnore] public float damageMultiplier => attachmentScriptable.damageMultiplier;
    [JsonIgnore] public float aimDistanceZ => attachmentScriptable.aimDistanceZ;
    [JsonIgnore] private Camera sightCamera;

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
            this.sightCamera = this.worldItem.transform.GetComponentInChildren<Camera>();
        }
    }

    public void SetActiveCamera(bool active)
    {
        if (this.sightCamera != null)
        {
            this.sightCamera.enabled = active;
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
