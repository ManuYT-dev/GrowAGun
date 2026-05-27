using UnityEngine;

public static class GlobalSystem
{
    public static void Initialize()
    {
        FileLogger.Init();
        Serializer.Init();
        InputHandler.Init();
        IDToScriptable.Init();
        IDToClass.Init();
        IDToPrefab.Init();

        Application.quitting += Exit;
        Debug.Log("[i] GlobalSystem initialized and Exit listener registered.");
    }

    private static void Exit()
    {
        Application.quitting -= Exit;
        Debug.Log("[i] Application is quitting... Executing GlobalSystem cleanup.");

        Serializer.Save();
    }
}
