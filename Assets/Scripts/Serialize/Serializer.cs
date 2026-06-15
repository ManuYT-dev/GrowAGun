using Newtonsoft.Json;
using System.IO;
using UnityEngine;

public static class Serializer
{
    public static string saveDirectory;
    public static SaveDataPackage savePackage;
    public static string fileName = "save.json";

    public static void Init()
    {
        Serializer.saveDirectory = Path.GetFullPath(Path.Combine(Application.dataPath, "../Saves"));
        if (!Directory.Exists(Serializer.saveDirectory))
        {
            Directory.CreateDirectory(Serializer.saveDirectory);
        }

        Serializer.savePackage = new SaveDataPackage();
    }

    public static void Save()
    {
        savePackage.SavedGlobalVariables = new();

        savePackage.SavedEntities = new();
        savePackage.SavedEntities.GatherSceneEntities();

        savePackage.SavedWorldItems = new();
        savePackage.SavedWorldItems.GatherSceneWorldItems();

        Player.PlayerStatsSave();

        string json = JsonConvert.SerializeObject(savePackage, GlobalVariables.Instance.Settings);
        File.WriteAllText(Path.Combine(Serializer.saveDirectory, fileName), json);

        Debug.Log("[i] Successfully saved global world state package.");
    }

    public static void Load()
    {
        if (!StaticLoadData.LoadGame)
            return;

        string path = Path.Combine(Serializer.saveDirectory, fileName);
        if (!File.Exists(path))
        {
            Debug.LogWarning("[w] Error Loading: World save file does not exist at " + path);
            return;
        }

        string json = File.ReadAllText(path);
        savePackage = JsonConvert.DeserializeObject<SaveDataPackage>(json, GlobalVariables.Instance.Settings);

        savePackage.SavedGlobalVariables.UpdateValues();
        savePackage.SavedEntities.Load();
        savePackage.SavedWorldItems.Load();
        Debug.LogWarning(savePackage.SavedEntities.ToString());
    }
}
