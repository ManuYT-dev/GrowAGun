using UnityEngine;

[CreateAssetMenu(fileName = "PotScriptable", menuName = "Scriptable Objects/PotScriptable")]
public class PotScriptable : ItemScriptable
{
    [SerializeField] public LayerMask mask;
    [SerializeField] public LayerMask ignoreMask;
}
