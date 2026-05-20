using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public string gameSceneName = "SampleScene";
    public string settingsSceneName = "Settings";
    public void NewGame()
    {
        SceneManager.LoadSceneAsync(this.gameSceneName);
        Debug.Log("Loading game scene");
    }

    public void Load()
    {
        Debug.Log("Loading save menu");
    }

    public void Settings()
    {
        SceneManager.LoadSceneAsync(this.settingsSceneName);
        Debug.Log("Opening settings menu");
    }

    public void Quit()
    {
        Debug.Log("Exiting");
        Application.Quit(0);
    }
}
