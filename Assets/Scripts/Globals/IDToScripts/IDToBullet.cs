using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public static class IDToBullet
{
    static private Dictionary<BulletID, BulletScriptable> AllBullets;
    static private Dictionary<BulletType, BulletScriptable[]> AllBulletTypes;

    static public void Init()
    {
        AllBullets = new();
        AllBulletTypes = new();

        Dictionary<BulletType, List<BulletScriptable>> tempDict = new();
        BulletScriptable[] bulletScriptables = Resources.LoadAll<BulletScriptable>("Scriptables");

        foreach (BulletScriptable bullet in bulletScriptables)
        {
            if (!AllBullets.TryAdd(bullet.bulletID, bullet))
            {
                Debug.LogWarning($"[w] BulletID {bullet.bulletID} is already added to BulletScriptable list");
                continue;
            }

            if (!tempDict.ContainsKey(bullet.bulletType))
            {
                tempDict.Add(bullet.bulletType, new());
            }

            tempDict[bullet.bulletType].Add(bullet);
        }

        foreach (KeyValuePair<BulletType, List<BulletScriptable>> kvp in tempDict)
        {
            AllBulletTypes.Add(kvp.Key, kvp.Value.ToArray()); 
        }

        Debug.Log("[i] IDToBullet initialized");
    }


    static public BulletScriptable? GetBulletByID(BulletID bulletID)
    {
        if (!IDExists(bulletID))
        {
            Debug.LogWarning($"[w] There is no bullet with the ID {bulletID}");
            return null;
        }
        return AllBullets[bulletID];
    }

    static public bool TryGetBulletByID(BulletID bulletID, out BulletScriptable? bullet)
    {
        bullet = GetBulletByID(bulletID);

        if (bullet == null)
        {
            Debug.LogWarning($"[w] There is no bullet with the ID {bulletID}");
            return false;
        }
        return true;
    }

    static public BulletScriptable[]? GetBulletsByType(BulletType bulletType)
    {
        if (!TypeExists(bulletType))
        {
            Debug.LogWarning($"[w] There is no bullet with the type {bulletType}");
            return null;
        }
        return AllBulletTypes[bulletType];
    }

    static public bool TryGetBulletsByType(BulletType bulletType, out BulletScriptable[]? bullets)
    {
        bullets = GetBulletsByType(bulletType);

        if (bullets == null || bullets.Length == 0)
        {
            Debug.LogWarning($"[w] There is no object with the ID {bulletType}");
            return false;
        }
        return true;
    }

    static private bool IDExists(BulletID bulletID)
    {
        if (AllBullets.ContainsKey(bulletID))
            return true;
        return false;
    }

    static private bool TypeExists(BulletType bulletType)
    {
        if (AllBulletTypes.ContainsKey(bulletType))
            return true;
        return false;
    }
}
