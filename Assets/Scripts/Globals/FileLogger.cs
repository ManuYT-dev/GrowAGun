using System.IO;
using Unity.VisualScripting;
using UnityEngine;

public class FileLogger
{
    static public string filePath;
    static private bool initiated = false;
    public static void Init()
    {
        Application.logMessageReceived += HandleLog;
        string logDirectory = Path.GetFullPath(Path.Combine(Application.dataPath, "../Logs"));
        if (!Directory.Exists(logDirectory))
        {
            Directory.CreateDirectory(logDirectory);
        }
        filePath = Path.Combine(logDirectory, "GAG_LOG.txt");
        File.WriteAllText(filePath,"");
        initiated = true;
        Debug.Log("[i] Logger initialized");
    }

    private static void HandleLog(string logString, string stackTrace, LogType type)
    {
        if (initiated)
        {
            File.AppendAllText(filePath, $"{stackTrace}, [{type}]: {logString}");
        }
    }
}
