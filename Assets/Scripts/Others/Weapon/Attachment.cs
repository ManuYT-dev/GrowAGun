using UnityEngine;
using Newtonsoft.Json;

[System.Serializable]
public class Attachment: Item
{
    [Header("Attachment Settings")]
    [JsonIgnore] public AttachmentScriptable attachmentScriptable;
    [JsonIgnore] public AttachmentType attachmentType => attachmentScriptable.Type;
    [JsonIgnore] public float shootIntervalMultiplier => attachmentScriptable.shootIntervalMultiplier;
    [JsonIgnore] public float damageMultiplier => attachmentScriptable.damageMultiplier;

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
    }
}
