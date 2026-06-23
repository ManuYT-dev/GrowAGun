using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class PauseMenu: BaseBehaviour
{
    public string GameSceneName = "Map";
    public string settingsSceneName = "SettingsMenu";
    public string MainMenuSceneName = "MainMenu";
    public void Continue()
    {
        Time.timeScale = 1f;
        SceneManager.UnloadSceneAsync(this.gameObject.scene);
        GlobalVariables.Instance.InUI = false;
        GlobalVariables.Instance.InPauseMenu = false;
        Debug.Log("[i] Continuing");
    }

    public void Settings()
    {
        SceneManager.LoadSceneAsync(this.settingsSceneName, LoadSceneMode.Additive);
        Debug.Log("[i] Opening settings menu from Pause");
    }

    public void Save()
    {
        //ChatGPT Prompt: nein schau es bleibt jetzt rot wenn ich es einmal clicke bis ich nichts anderes erklären
        //Start
        EventSystem.current.SetSelectedGameObject(null);
        //Ende
        Serializer.Save();
        Debug.Log("[i] Saving");
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;
        InputHandler.Reset();
        SceneManager.LoadScene(this.MainMenuSceneName);
        Debug.Log("[i] Opening main menu from Pause");
    }
}
