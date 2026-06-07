using UnityEngine;

public class UIMananger : MonoBehaviour
{
    public static UIMananger Instance;
    public GameObject Crosshair;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }
        Debug.Log("[i] UIMananger initialized");
    }

    public static void ShowCrosshair(bool show)
    {
        if (UIMananger.Instance == null)
        {
            Debug.LogWarning("[w] There is no Instance of UIManager");
            return;
        }

        if (UIMananger.Instance.Crosshair == null)
        {
            Debug.LogWarning("[w] There is no Crosshair set in UIManager");
            return;
        }

        UIMananger.Instance.Crosshair.SetActive(show);
    }
}
