using UnityEngine;
using System.Collections.Generic;
using TMPro;
using UnityEngine.InputSystem;

// Gemini start: Generate the UI for me
public class AmmoSidebarManager : MonoBehaviour
{
    public static AmmoSidebarManager Instance;
    [Header("UI References")]
    public Transform sidebarContent; // Drag the ScrollView's 'Content' here
    public GameObject categoryPrefab; // Drag your Category Prefab here
    public GameObject ammoStackPrefab; // Drag your Item Prefab here

    public void Awake()
    {
        if (Instance != null)
        {
            Destroy(this.gameObject);
            return;
        }
        Instance = this;
    }

    // Call this whenever the player opens the inventory
    public void RefreshAmmoSidebar()
    {
        // 1. Clear any old UI elements so we don't duplicate them
        foreach (Transform child in this.sidebarContent)
        {
            Destroy(child.gameObject);
        }

        // 2. Iterate through the dictionary in GlobalVariables
        foreach (KeyValuePair<BulletType, AmmoStack[]> reserve in GlobalVariables.Instance.AmmoReserves)
        {
            BulletType currentType = reserve.Key;
            AmmoStack[] stacks = reserve.Value;

            // Skip invalid types
            if (currentType == BulletType.Null || stacks == null || stacks.Length == 0)
                continue;

            // 3. Spawn the Category Header
            GameObject categoryObj = Instantiate(this.categoryPrefab, this.sidebarContent);

            if (categoryObj.TryGetComponent(out AmmoCategoryUI categoryUI))
            {
                // Set the header text (e.g., "Light_9mm")
                categoryUI.SetupCategory(currentType.ToString());

                // 4. Spawn all Ammo Stacks inside this category's container
                for (int i = 0; i < stacks.Length; i++)
                {
                    AmmoStack stack = stacks[i];
                    GameObject stackObj = Instantiate(this.ammoStackPrefab, categoryUI.stackContainer.transform);

                    if (stackObj.TryGetComponent(out AmmoStackItemUI itemUI))
                    {
                        // Prüfen, ob dieser Index gerade in den GlobalVariables als aktiv gespeichert ist
                        bool isCurrentlySelected = (GlobalVariables.Instance.SelectedAmmoIndices.ContainsKey(currentType) &&
                                                    GlobalVariables.Instance.SelectedAmmoIndices[currentType] == i);

                        // Dem Skript alle Daten übergeben
                        itemUI.Setup(currentType, i, stack.bulletID.ToString(), stack.Bullets, isCurrentlySelected);
                    }
                    else
                    {
                        Debug.LogWarning("[w] Das AmmoStackItem Prefab braucht das AmmoStackItemUI Skript!");
                    }
                }
            }
        }
    }
}
// Gemini end