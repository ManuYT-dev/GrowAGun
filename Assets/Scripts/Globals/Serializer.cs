using Newtonsoft.Json;
using System.IO;
using UnityEngine;

public static class Serializer
{
    private static string saveDirectory;
    private static string fileName = "GlobalVariablesSave.json";
    public static void Init()
    {
        Serializer.saveDirectory = Path.GetFullPath(Path.Combine(Application.dataPath, "../Saves"));
        if (!Directory.Exists(Serializer.saveDirectory))
        {
            Directory.CreateDirectory(Serializer.saveDirectory);
        }
    }

    public static void SaveGlobalVariables()
    {
        string json = JsonConvert.SerializeObject(new GlobalVariablesSerialize(), GlobalVariables.Instance.Settings);
        File.WriteAllText(Path.Combine(Serializer.saveDirectory, fileName), json);
        Debug.Log("[i] Succesfully saved GlobalVariables");
    }

    public static void LoadGlobalVariables()
    {
        string fileName = "GlobalVariablesSave.json";
        if (!File.Exists(Path.Combine(Serializer.saveDirectory, fileName))){
            Debug.LogWarning("[w] Error Loading GlobalVariables file doesnt exist");
            return;
        }

        string json = File.ReadAllText(Path.Combine(Serializer.saveDirectory, fileName));
        GlobalVariablesSerialize loadedData = JsonConvert.DeserializeObject<GlobalVariablesSerialize>(json);
        loadedData.UpdateValues();
        Debug.Log("[i] Succesfully loaded GlobalVariables from save");
    }
}
