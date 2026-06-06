using UnityEngine;

[CreateAssetMenu(fileName = "AttachmentScriptable", menuName = "Inventory/AttachmentScriptable")]
public class AttachmentScriptable : ItemScriptable
{
    [Header("Attachment Data")]
    public AttachmentType Type;
    public float shootIntervalMultiplier = 0.5f;
    public float damageMultiplier = 1;
}
