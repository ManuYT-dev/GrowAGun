using UnityEngine;

[CreateAssetMenu(fileName = "AttachmentScriptable", menuName = "Inventory/AttachmentScriptable")]
public class AttachmentScriptable : ItemScriptable
{
    [Header("Attachment Data")]
    public AttachmentType Type;
    public float shootIntervalMultiplier = 1;
    public float damageMultiplier = 1;
}
