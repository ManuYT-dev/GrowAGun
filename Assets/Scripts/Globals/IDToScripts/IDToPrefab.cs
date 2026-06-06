using System.Collections.Generic;
using UnityEngine;

public class IDToPrefab
{
    static public Dictionary<PrefabID, GameObject> AllPrefabs { get; private set; }
    static public void Init()
    {
        AllPrefabs = new();
        GameObject[] gameObjects = Resources.LoadAll<GameObject>("Prefabs");

        foreach (GameObject prefab in gameObjects)
        {
            if (prefab.TryGetComponent(out BaseBehaviour baseScript))
            {
                if (baseScript.prefabID == PrefabID.Null)
                {
                    Debug.LogWarning($"[w] PrefabID of \"{prefab.name}\" not set");
                    continue;
                }
                try
                {
                    AllPrefabs.Add(baseScript.prefabID, prefab);
                }
                catch
                {
                    Debug.LogError($"[e] This Prefab ID is already taken. Prefab ID: \"{baseScript.prefabID}\" | Name Owner: \"{AllPrefabs[baseScript.prefabID].name}\" | Claimíng Ownership: \"{prefab.name}\"");
                }
            }
        }
        Debug.Log("[i] IDToPrefab initialized");
    }

    static public GameObject? GetPrefab(PrefabID itemID)
    {
        if (!IDExists(itemID))
        {
            Debug.LogWarning($"[w] Prefab of PrefabID: \"{itemID.ToString()}\" not set");
            return null;
        }           
        return AllPrefabs[itemID];
    }

    static public bool TryGetPrefab(PrefabID itemID, out GameObject? item)
    {
        item = GetPrefab(itemID);
        if (item == null)
        {            
            return false;
        }

        return true;
    }

    static private bool IDExists(PrefabID itemID)
    {
        if (AllPrefabs.ContainsKey(itemID))
            return true;
        return false;
    }
}
