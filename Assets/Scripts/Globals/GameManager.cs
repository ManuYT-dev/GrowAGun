using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : BaseBehaviour
{
    public void Awake()
    {
        this.gameObject.AddComponent<GlobalVariables>();
        GlobalVariables.Instance.gameManager = this;          
        InputHandler.General.MenuClose.performed += _ => { if (!GlobalVariables.Instance.InUI) { SceneManager.LoadSceneAsync(GlobalVariables.Instance.PauseMenuName, LoadSceneMode.Additive); Time.timeScale = 0f; } };            
        Debug.Log("[i] GameManager initialized");
    }
}
