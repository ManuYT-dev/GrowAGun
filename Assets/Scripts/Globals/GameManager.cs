using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : BaseBehaviour
{
    public void Awake()
    {
        this.gameObject.AddComponent<GlobalVariables>();
        GlobalVariables.Instance.gameManager = this;
        InputHandler.General.MenuClose.performed += _ => this.HandlePauseMenu();           
        Debug.Log("[i] GameManager initialized");
    }

    private void HandlePauseMenu()
    {
        if (!GlobalVariables.Instance.InUI && Time.timeScale != 0)
        {
            SceneManager.LoadSceneAsync(GlobalVariables.Instance.PauseMenuName, LoadSceneMode.Additive);
            Time.timeScale = 0f;
            GlobalVariables.Instance.InUI = true;
            GlobalVariables.Instance.InPauseMenu = true;
        }
    }
}
