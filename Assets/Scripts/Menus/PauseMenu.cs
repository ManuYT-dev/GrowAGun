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
        Debug.Log("Continueing");
    }

    public void Settings()
    {
        SceneManager.LoadSceneAsync(this.settingsSceneName, LoadSceneMode.Additive);
        Debug.Log("Opening settings menu from Pause");
    }

    public void Save()
    {
        Serializer.Save();
        Debug.Log("Opening settings menu");
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;
        InputHandler.Reset();
        SceneManager.LoadScene(this.MainMenuSceneName);         
    }
}
