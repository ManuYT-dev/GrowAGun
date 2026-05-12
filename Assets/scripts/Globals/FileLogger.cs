using System.Diagnostics;
using System.IO;
using UnityEngine;

public class FileLogger
{
    public static void Init()
    {
        Application.logMessageReceived += HandleLog;
        string path = Path.Combine(Application.persistentDataPath, "GAG_LOG.txt");
        File.WriteAllText(path,"");
    }

    private static void HandleLog(string logString, string stackTrace, LogType type)
    {
        // ChatGPT Prompt:, [Warning]: Detected one or more triangles where the distance between any 2 vertices is greater than 500 units. The resulting Triangle Mesh can impact simulation and query stability. It is recommended to tessellate meshes that have large triangles. Source mesh name: pb_Mesh-29550 wieso nur das drinnen
        string path = Path.Combine(Application.persistentDataPath, "GAG_LOG.txt");
        // ChatGPT Ende        
        File.AppendAllText(path, $"{stackTrace}, [{type}]: {logString}");
    }
}
