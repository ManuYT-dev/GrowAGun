using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    public GameObject Crosshair;
    public GameObject UiWeaponObjPrefab;
    public GameObject UIPlayerStatsPrefab;
    [HideInInspector] public UIWeaponManager UIweaponManager;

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

        GameObject UiWeaponObj = Instantiate(this.UiWeaponObjPrefab, this.transform);
        this.UIweaponManager = UiWeaponObj.GetComponent<UIWeaponManager>();
        if (this.UIweaponManager == null)
        {
            Debug.LogError("[e] UiWeaponObjPrefab component wasn´t added to the UI");
        }

        Instantiate(this.UIPlayerStatsPrefab, this.transform).transform.SetAsFirstSibling();

        Debug.Log("[i] UIMananger initialized");
    }

    public static void ShowCrosshair(bool show)
    {
        if (UIManager.Instance == null)
        {
            Debug.LogWarning("[w] There is no Instance of UIManager");
            return;
        }

        if (UIManager.Instance.Crosshair == null)
        {
            Debug.LogWarning("[w] There is no Crosshair set in UIManager");
            return;
        }

        UIManager.Instance.Crosshair.SetActive(show);
    }
}
