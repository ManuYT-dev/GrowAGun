using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "SeedDetektorScriptable", menuName = "Inventory/SeedDetektorScriptable")]
public class SeedDetektorScriptable : ItemScriptable
{
    [Header("SeedDetektorScriptable Settings")]
    public GameObject uiPrefab;
    public Sprite circleEnabled;
    public Sprite circleDisabled;

    public void CreateUI()
    {
        if (GameObject.Find("Active_SeedDetectorUI") != null)
        {
            Debug.Log("UI already exists.");
            return;
        }

        GameObject canvasObj = GameObject.FindGameObjectWithTag("MainCanvas");
        if (canvasObj == null)
        {
            Canvas canvas = FindFirstObjectByType<Canvas>();
            if (canvas != null) canvasObj = canvas.gameObject;
        }

        if (canvasObj == null) return;

        GameObject uiInstance = Instantiate(uiPrefab, canvasObj.transform);
        uiInstance.name = "Active_SeedDetectorUI";

        UpdateDotDesigns(uiInstance, false);
    }

    public void UpdateDotDesigns(GameObject uiInstance, bool useDesignEnable)
    {
        if (uiInstance == null) return;

        Sprite selectedSprite = useDesignEnable ? this.circleEnabled : this.circleDisabled;

        Image[] dots = uiInstance.GetComponentsInChildren<Image>();

        foreach (Image dot in dots)
        {
            if (dot.gameObject.name.Contains("Dot"))
            {
                dot.sprite = selectedSprite;
            }
        }
    }
}
