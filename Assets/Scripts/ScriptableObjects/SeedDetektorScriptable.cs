using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "SeedDetektorScriptable", menuName = "Inventory/SeedDetektorScriptable")]
public class SeedDetektorScriptable : ItemScriptable
{
    [Header("SeedDetektorScriptable Settings")]
    public GameObject uiPrefab;
    public Sprite circleEnabled;
    public Sprite circleDisabled;

    [HideInInspector]
    public GameObject activeUIInstance;

    // Default configuration
    private string canvasName = "Active_SeedDetectorUI";

    public void CreateUI()
    {
        // Gemini start: How can i find the current main canvas or create one if one doesnt exist
        if (this.activeUIInstance != null)
        {
            Debug.Log("UI already exists in cache.");
            return;
        }

        GameObject existingUI = GameObject.Find(this.canvasName);
        if (existingUI != null)
        {
            this.activeUIInstance = existingUI;
            return;
        }

        GameObject canvasObj = GameObject.FindGameObjectWithTag("MainCanvas");
        if (canvasObj == null)
        {
            Canvas canvas = FindFirstObjectByType<Canvas>();
            if (canvas != null)
                canvasObj = canvas.gameObject;
        }
        // Gemini end

        if (canvasObj == null)
            return;

        this.activeUIInstance = Instantiate(uiPrefab, canvasObj.transform);
        this.activeUIInstance.name = this.canvasName;

        this.UpdateDotDesigns(0);
        this.SetUIVisibility(false);
    }

    public void UpdateDotDesigns(int activeDotCount)
    {
        if (this.activeUIInstance == null)
            return;

        activeDotCount = Mathf.Clamp(activeDotCount, 0, 5);
        int currentDotIndex = 0;

        foreach (Transform child in this.activeUIInstance.transform)
        {
            Image dotImage = child.GetComponent<Image>();

            if (dotImage != null && child.name.Contains("Dot"))
            {
                if (currentDotIndex < activeDotCount)
                {
                    dotImage.sprite = this.circleEnabled;
                }
                else
                {
                    dotImage.sprite = this.circleDisabled;
                }

                currentDotIndex++;
            }
        }
    }

    public void SetUIVisibility(bool showUI)
    {
        if (this.activeUIInstance != null)
        {
            this.activeUIInstance.SetActive(showUI);
        }
        else
        {
            Debug.LogWarning($"[w] activeUIInstance is null. Could not hide/show.");
        }
    }
}