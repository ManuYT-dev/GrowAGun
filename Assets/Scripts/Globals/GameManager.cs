using UnityEngine;

public class GameManager : BaseBehaviour
{
    public void Awake()
    {
        GlobalSystem.Initialize();
        this.gameObject.AddComponent<GlobalVariables>();
        GlobalVariables.Instance.gameManager = this;
        Debug.Log("[i] GameManager initialized");
    }
}
