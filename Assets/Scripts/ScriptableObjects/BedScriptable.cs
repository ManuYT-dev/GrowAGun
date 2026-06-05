using UnityEngine;

[CreateAssetMenu(fileName = "BedScriptable", menuName = "Scriptable Objects/BedScriptable")]
public class BedScriptable : ItemScriptable
{
    [SerializeField] public LayerMask mask;
}
