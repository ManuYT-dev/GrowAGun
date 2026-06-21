using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Gemini start: Generate the UI for me
public class AmmoCategoryUI : MonoBehaviour
{
    [Header("References")]
    public TextMeshProUGUI categoryNameText;
    public Button expandButton;
    public GameObject stackContainer;

    private bool isExpanded = false;

    private void Awake()
    {
        // Bind the button click to our toggle function
        this.expandButton.onClick.AddListener(this.ToggleExpand);

        // Start completely collapsed
        this.stackContainer.SetActive(this.isExpanded);
    }

    public void SetupCategory(string typeName)
    {
        this.categoryNameText.text = typeName;
    }

    private void ToggleExpand()
    {
        this.isExpanded = !this.isExpanded;
        this.stackContainer.SetActive(this.isExpanded);

        // Force Unity to recalculate the layout sizes so items below this get pushed down
        LayoutRebuilder.ForceRebuildLayoutImmediate(this.transform.parent.GetComponent<RectTransform>());
    }
}
// Gemini end