using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.UI;

// Gemini start: I am to lazy to make the input handling i already created all the prefabs for you and did the structuring.
// You only need to make the code for me to read if a user makes inputs and then override the inputsystempackage control
public class RebindUI_Row : MonoBehaviour
{
    public TextMeshProUGUI actionNameText;

    [Header("Primary Bind")]
    public Button primaryButton;
    public TextMeshProUGUI primaryButtonText;

    [Header("Secondary Bind")]
    public Button secondaryButton;
    public TextMeshProUGUI secondaryButtonText;

    private InputAction actionToRebind;
    private InputActionRebindingExtensions.RebindingOperation rebindingOperation;

    private int boundPrimaryIndex = -1;
    private int boundSecondaryIndex = -1;

    public void Initialize(InputAction action)
    {
        this.actionToRebind = action;
        this.actionNameText.text = action.name;

        int primaryIndex = -1;
        int secondaryIndex = -1;

        for (int i = 0; i < action.bindings.Count; i++)
        {
            if (action.bindings[i].isComposite) continue;

            string path = action.bindings[i].path;

            if (string.IsNullOrEmpty(path) || path.Contains("<Keyboard>") || path.Contains("<Mouse>"))
            {
                if (primaryIndex == -1)
                    primaryIndex = i;
                else if (secondaryIndex == -1)
                {
                    secondaryIndex = i;
                    break;
                }
            }
        }

        if (secondaryIndex == -1)
        {
            action.AddBinding("");
            secondaryIndex = action.bindings.Count - 1;
        }

        this.boundPrimaryIndex = primaryIndex;
        this.boundSecondaryIndex = secondaryIndex;

        this.SetupButton(primaryIndex, this.primaryButton, this.primaryButtonText);
        this.SetupButton(secondaryIndex, this.secondaryButton, this.secondaryButtonText);
    }

    public void InitializeComposite(InputAction action, string partName)
    {
        this.actionToRebind = action;

        this.actionNameText.text = $"{action.name} - {partName.ToUpper()}";

        int primaryIndex = -1;
        int secondaryIndex = -1;

        for (int i = 0; i < action.bindings.Count; i++)
        {
            if (action.bindings[i].isPartOfComposite && action.bindings[i].name.ToLower() == partName.ToLower())
            {
                string path = action.bindings[i].path;

                if (string.IsNullOrEmpty(path) || path.Contains("<Keyboard>") || path.Contains("<Mouse>"))
                {
                    if (primaryIndex == -1) primaryIndex = i;
                    else if (secondaryIndex == -1)
                    {
                        secondaryIndex = i;
                        break;
                    }
                }
            }
        }

        this.boundPrimaryIndex = primaryIndex;
        this.boundSecondaryIndex = secondaryIndex;

        this.SetupButton(primaryIndex, primaryButton, primaryButtonText);
        this.SetupButton(secondaryIndex, secondaryButton, secondaryButtonText);
    }

    private void SetupButton(int bindingIndex, Button button, TextMeshProUGUI buttonText)
    {
        if (bindingIndex != -1 && bindingIndex < this.actionToRebind.bindings.Count)
        {
            string displayStr = this.actionToRebind.GetBindingDisplayString(bindingIndex);
            buttonText.text = string.IsNullOrEmpty(displayStr) ? "-" : displayStr;

            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => StartRebinding(bindingIndex, buttonText));
        }
    }

    private void StartRebinding(int bindingIndex, TextMeshProUGUI buttonText)
    {
        MasterSettingsManager.isRebinding = true;

        buttonText.text = "Waiting...";
        this.primaryButton.interactable = false;
        this.secondaryButton.interactable = false;

        this.actionToRebind.Disable();

        this.rebindingOperation = actionToRebind.PerformInteractiveRebinding(bindingIndex)
            .WithCancelingThrough("<Keyboard>/escape")
            .OnMatchWaitForAnother(0.1f)
            .OnComplete(operation =>
            {
                operation.Dispose();
                CheckForDuplicates(bindingIndex, buttonText);
            })
            .OnCancel(operation =>
            {
                operation.Dispose();
                this.actionToRebind.Enable();
                MasterSettingsManager.isRebinding = false;

                RefreshText();

                this.primaryButton.interactable = true;
                if (actionToRebind.bindings.Count > 1)
                    this.secondaryButton.interactable = true;
            })
            .Start();
    }

    private void CheckForDuplicates(int bindingIndex, TextMeshProUGUI buttonText)
    {
        string newPath = this.actionToRebind.bindings[bindingIndex].effectivePath;

        InputAction duplicateAction = null;
        int duplicateBindingIndex = -1;

        foreach (InputAction action in this.actionToRebind.actionMap.actions)
        {
            for (int i = 0; i < action.bindings.Count; i++)
            {
                if (action == this.actionToRebind && i == bindingIndex)
                    continue;

                if (action.bindings[i].isComposite)
                    continue;

                if (action.bindings[i].effectivePath == newPath)
                {
                    duplicateAction = action;
                    duplicateBindingIndex = i;
                    break;
                }
            }
            if (duplicateAction != null)
                break;
        }

        if (duplicateAction != null)
        {
            // Format the name nicely. If it's a composite part, add the direction (e.g., "MOVE - DOWN")
            string duplicateName = duplicateAction.name.ToUpper();
            if (duplicateAction.bindings[duplicateBindingIndex].isPartOfComposite)
            {
                duplicateName += " - " + duplicateAction.bindings[duplicateBindingIndex].name.ToUpper();
            }

            MasterSettingsManager.Instance.ShowDuplicateWarning(
                newPath,
                duplicateName,
                () => { // ON CONFIRM
                    duplicateAction.ApplyBindingOverride(duplicateBindingIndex, "");
                    this.FinishRebinding(bindingIndex, buttonText);

                    RebindUI_Row[] allRows = FindObjectsByType<RebindUI_Row>(FindObjectsSortMode.None);
                    foreach (RebindUI_Row row in allRows)
                    {
                        row.RefreshText();
                    }
                },
                () => { // ON CANCEL
                    this.actionToRebind.RemoveBindingOverride(bindingIndex);

                    this.RefreshText();

                    this.actionToRebind.Enable();
                    this.primaryButton.interactable = true;
                    if (actionToRebind.bindings.Count > 1)
                        this.secondaryButton.interactable = true;
                    MasterSettingsManager.isRebinding = false;
                }
            );
        }
        else
        {
            this.FinishRebinding(bindingIndex, buttonText);
        }
    }

    private void FinishRebinding(int bindingIndex, TextMeshProUGUI buttonText)
    {
        this.RefreshText();

        this.actionToRebind.Enable();

        this.primaryButton.interactable = true;
        if (this.actionToRebind.bindings.Count > 1)
            this.secondaryButton.interactable = true;

        MasterSettingsManager.isRebinding = false;
    }

    public void RefreshText()
    {
        if (this.actionToRebind == null)
            return;

        if (this.boundPrimaryIndex != -1 && this.boundPrimaryIndex < this.actionToRebind.bindings.Count)
        {
            string displayStr = this.actionToRebind.GetBindingDisplayString(this.boundPrimaryIndex);
            this.primaryButtonText.text = string.IsNullOrEmpty(displayStr) ? "-" : displayStr;
        }

        if (this.boundSecondaryIndex != -1 && this.boundSecondaryIndex < this.actionToRebind.bindings.Count)
        {
            string displayStr = this.actionToRebind.GetBindingDisplayString(this.boundSecondaryIndex);
            this.secondaryButtonText.text = string.IsNullOrEmpty(displayStr) ? "-" : displayStr;
        }
    }
}
// gemini end
