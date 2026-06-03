using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : BaseBehaviour
{
    public string gameSceneName = "Map";
    public string settingsSceneName = "SettingsMenu";
    public bool buttonClicked = false;

    public void NewGame(bool loadGame = false)
    {
        StaticLoadData.LoadGame = loadGame;
        InputHandler.Reset();

        SceneManager.LoadScene(this.gameSceneName);
        Debug.Log("Loading game scene");
    }

    public void Load()
    {
        this.NewGame(true);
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
