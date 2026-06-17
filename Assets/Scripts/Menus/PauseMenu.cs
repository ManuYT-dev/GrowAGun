using UnityEngine;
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
        Debug.Log("[i] Continuing");
    }

    public void Settings()
    {
        SceneManager.LoadSceneAsync(this.settingsSceneName, LoadSceneMode.Additive);
        Debug.Log("[i] Opening settings menu from Pause");
    }

    public void Save()
    {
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
