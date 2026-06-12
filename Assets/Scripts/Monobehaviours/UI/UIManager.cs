using UnityEngine;

public class UIMananger : MonoBehaviour
{
    public static UIMananger Instance;
    public GameObject Crosshair;
    public GameObject UiWeaponObjPrefab;
    public UIWeaponManager UIweaponManager;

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

        GameObject UiWeaponObj = Instantiate(this.UiWeaponObjPrefab);
        UiWeaponObj.transform.SetParent(this.transform);
        this.UIweaponManager = UiWeaponObj.GetComponent<UIWeaponManager>();
        if (this.UIweaponManager == null)
        {
            Debug.LogError("[e] UiWeaponObjPrefab component wasn´t added to the UI");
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
