using UnityEngine;

[CreateAssetMenu(fileName = "SeedScriptables", menuName = "Inventory/SeedScriptables")]
public class SeedScriptables : ItemScriptable
{
    [Header("SeedScriptable Settings")]
    public GameObject Weapon;
    public float Growthtime;
    public Color32 Color32;
}
