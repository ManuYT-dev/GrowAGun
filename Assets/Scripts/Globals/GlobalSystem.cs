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
        Serializer.Init();
        InputHandler.Init();
        IDToScriptable.Init();
        IDToClass.Init();

        Application.quitting += Exit;
        Debug.Log("[i] GlobalSystem initialized and Exit listener registered.");
    }

    private static void Exit()
    {
        Application.quitting -= Exit;
        Debug.Log("[i] Application is quitting... Executing GlobalSystem cleanup.");

        Serializer.SaveGlobalVariables();
        EntitySerialize.SaveAllEntities();
    }
}
