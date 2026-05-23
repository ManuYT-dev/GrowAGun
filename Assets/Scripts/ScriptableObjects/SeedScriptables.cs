using UnityEngine;

[CreateAssetMenu(fileName = "SeedScriptables", menuName = "Scriptable Objects/SeedScriptables")]
public class SeedScriptables : ScriptableObject
{
    [Header("SeedScriptable Settings")]
    public GameObject Weapon;
    public float Growthtime;
}
