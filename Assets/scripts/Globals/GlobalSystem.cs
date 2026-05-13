using System.Linq;
using UnityEngine;

public static class GlobalSystem
{
    // Alles in Initialize wird ausgef�hrt bevor das Spiel ladet
    // Chatgpt Start:
    // Prompt: Gibt es in Unity eine m�glichkeit code am anfang vom Projekt auszuf�hren 
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    // Chatgpt ende
    private static void Initialize()
    {
        FileLogger.Init();
        InputHandler.Init();
        IDToScriptable.Init();
        IDToClass.Init();
    }
}
