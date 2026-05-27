using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.UI;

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

    // Standard single-button actions
    // Standard single-button actions
    public void Initialize(InputAction action)
    {
        actionToRebind = action;
        actionNameText.text = action.name;

        int primaryIndex = -1;
        int secondaryIndex = -1;

        // PC FILTER: Loop through all bindings to find the first two Keyboard/Mouse slots
        for (int i = 0; i < action.bindings.Count; i++)
        {
            if (action.bindings[i].isComposite) continue; // Skip the composite root

            string path = action.bindings[i].path;
            if (string.IsNullOrEmpty(path)) continue;

            // ONLY accept Keyboard or Mouse bindings
            if (path.Contains("<Keyboard>") || path.Contains("<Mouse>"))
            {
                if (primaryIndex == -1)
                {
                    primaryIndex = i;
                }
                else if (secondaryIndex == -1)
                {
                    secondaryIndex = i;
                    break; // We found both PC bindings, stop searching
                }
            }
        }

        SetupButton(primaryIndex, primaryButton, primaryButtonText);
        SetupButton(secondaryIndex, secondaryButton, secondaryButtonText);
    }

    private void SetupButton(int bindingIndex, Button button, TextMeshProUGUI buttonText)
    {
        // Check if we found a valid index (-1 means it didn't find a PC binding)
        if (bindingIndex != -1 && bindingIndex < actionToRebind.bindings.Count)
        {
            buttonText.text = actionToRebind.GetBindingDisplayString(bindingIndex);

            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => StartRebinding(bindingIndex, buttonText));
        }
        else
        {
            buttonText.text = "-";
            button.interactable = false;
        }
    }

    // 4-Key Vector2 (Composite) actions
    public void InitializeComposite(InputAction action, int bindingIndex)
    {
        actionToRebind = action;
        actionNameText.text = $"{action.name} - {action.bindings[bindingIndex].name.ToUpper()}";

        SetupButton(bindingIndex, primaryButton, primaryButtonText);

        secondaryButtonText.text = "-";
        secondaryButton.interactable = false;
    }

    private void StartRebinding(int bindingIndex, TextMeshProUGUI buttonText)
    {
        MasterSettingsManager.isRebinding = true;

        buttonText.text = "Waiting...";
        primaryButton.interactable = false;
        secondaryButton.interactable = false;

        actionToRebind.Disable();

        rebindingOperation = actionToRebind.PerformInteractiveRebinding(bindingIndex)
            .WithCancelingThrough("<Keyboard>/escape") // Tells the Input System that ESC cancels this bind
            .OnMatchWaitForAnother(0.1f)
            .OnComplete(operation => FinishRebinding(bindingIndex, buttonText))
            .OnCancel(operation => FinishRebinding(bindingIndex, buttonText))
            .Start();
    }

    private void FinishRebinding(int bindingIndex, TextMeshProUGUI buttonText)
    {
        buttonText.text = actionToRebind.GetBindingDisplayString(bindingIndex);

        rebindingOperation.Dispose();
        actionToRebind.Enable();

        primaryButton.interactable = true;

        if (actionToRebind.bindings.Count > 1)
        {
            secondaryButton.interactable = true;
        }

        // We are done binding, tell the Master script that ESC can close the menu again
        MasterSettingsManager.isRebinding = false;
    }
}