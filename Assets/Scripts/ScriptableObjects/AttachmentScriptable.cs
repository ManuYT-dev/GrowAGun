using UnityEngine;

[CreateAssetMenu(fileName = "AttachmentScriptable", menuName = "Inventory/AttachmentScriptable")]
public class AttachmentScriptable : ItemScriptable
{
    [Header("Attachment Data")]
    public AttachmentType Type;
}
