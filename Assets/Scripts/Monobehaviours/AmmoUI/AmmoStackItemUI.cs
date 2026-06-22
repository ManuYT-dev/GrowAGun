using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Gemini start: Generate the UI for me
public class AmmoStackItemUI : MonoBehaviour
{
    [Header("References")]
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI amountText;
    public Button clickButton;

    // Speichert die Daten für diesen speziellen Button
    private BulletType myType;
    private int myIndex;

    private void Awake()
    {
        if (this.clickButton != null)
        {
            this.clickButton.onClick.AddListener(this.OnItemClicked);
        }
    }

    // Wird vom Manager aufgerufen, wenn das Item gespawnt wird
    public void Setup(BulletType type, int index, string id, int amount, bool isSelected)
    {
        this.myType = type;
        this.myIndex = index;

        if (this.nameText != null) this.nameText.text = id;
        if (this.amountText != null) this.amountText.text = $"x{amount}";

        this.SetSelectedVisual(isSelected);
    }

    private void OnItemClicked()
    {
        // 1. Die globale Variable aktualisieren (Nutzt unsere SetAmmoIndex Methode!)
        GlobalVariables.Instance.SetAmmoIndex(this.myType, this.myIndex);

        // 2. Alle Geschwister-Objekte (die anderen Munitionsarten in dieser Kategorie) auf Schwarz setzen
        AmmoStackItemUI[] siblings = this.transform.parent.GetComponentsInChildren<AmmoStackItemUI>();
        foreach (AmmoStackItemUI sibling in siblings)
        {
            sibling.SetSelectedVisual(false);
        }

        // 3. Sich selbst auf Gelb setzen
        this.SetSelectedVisual(true);

        Debug.Log($"[i] Ausgewählt: {this.myType} -> Index {this.myIndex}");
    }

    public void SetSelectedVisual(bool isSelected)
    {
        // Wenn ausgewählt = Gelb, sonst = Schwarz
        Color targetColor = isSelected ? Color.violet : Color.black;

        if (this.nameText != null) this.nameText.color = targetColor;
        if (this.amountText != null) this.amountText.color = targetColor;
    }
}
// Gemini end