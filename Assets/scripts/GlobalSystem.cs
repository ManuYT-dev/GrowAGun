using UnityEngine;

public static class GlobalSystem
{
    // Alles in Initialize wird ausgeführt bevor das Spiel ladet
    // Chatgpt Start:
    // Prompt: Gibt es in Unity eine möglichkeit code am anfang vom Projekt auszuführen 
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    // Chatgpt ende
    private static void Initialize()
    {
        InputHandler.init();
    }
}
