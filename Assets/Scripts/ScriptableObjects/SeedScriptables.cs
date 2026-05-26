using UnityEngine;

[CreateAssetMenu(fileName = "SeedScriptables", menuName = "Inventory/SeedScriptables")]
public class SeedScriptables : ScriptableObject
{
    [Header("SeedScriptable Settings")]
    public GameObject Weapon;
    public float Growthtime;
}
