using UnityEngine;

public static class GlobalSystem
{
    // Alles in Initialize wird ausgeführt bevor das Spiel ladet
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Initialize()
    {
        InputHandler.init();
    }
}
