using UnityEngine;

public class GameManager : MonoBehaviour
{
    public void Awake()
    {
        this.gameObject.AddComponent<GlobalVariables>();
        GlobalVariables.Instance.gameManager = this;
        Debug.Log("[i] GameManager initialized");
    }
}
