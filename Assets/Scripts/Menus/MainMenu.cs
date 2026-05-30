using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : BaseBehaviour
{
    public string gameSceneName = "Map";
    public string settingsSceneName = "SettingsMenu";
    public void NewGame()
    {
        InputHandler.Enable();
        SceneManager.LoadSceneAsync(this.gameSceneName);
        Debug.Log("Loading game scene");
    }

    public void Load()
    {
        Debug.Log("Loading save menu");
    }

    public void Settings()
    {
        SceneManager.LoadSceneAsync(this.settingsSceneName, LoadSceneMode.Additive);
        Debug.Log("Opening settings menu");
    }

    public void Quit()
    {
        Debug.Log("Exiting");
        Application.Quit(0);
    }

}
