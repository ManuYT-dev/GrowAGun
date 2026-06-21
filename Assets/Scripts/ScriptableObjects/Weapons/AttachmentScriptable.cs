using UnityEngine;

[CreateAssetMenu(fileName = "AttachmentScriptable", menuName = "Weapon/AttachmentScriptable")]
public class AttachmentScriptable : ItemScriptable
{
    [Header("Attachment Data")]
    public AttachmentType Type;

    [Header("Data for Muzzles")]
    public float shootIntervalMultiplier = 1;
    public float damageMultiplier = 1;

    [Header("Data for Scopes")]
    public float aimDistanceZ = 0.5f;
    public float scopeFOV = -1f;
}
