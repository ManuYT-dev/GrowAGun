using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public string gameSceneName = "SampleScene";
    public string settingsSceneName = "Settings";
    public void NewGame()
    {
        Debug.Log("Game scene loading");
        SceneManager.LoadScene(this.gameSceneName);
    }

    public void Load()
    {
        Debug.Log("Loading save menu");
    }

    public void Settings()
    {
        Debug.Log("Opening Settings menu");
        SceneManager.LoadScene(this.settingsSceneName);
    }

    public void Quit()
    {
        Debug.Log("Exiting");
        Application.Quit(0);
    }
}
