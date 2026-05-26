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

    public void Initialize(InputAction action)
    {
        actionToRebind = action;
        actionNameText.text = action.name;

        // Index 0 is Primary, Index 1 is Secondary
        SetupButton(0, primaryButton, primaryButtonText);
        SetupButton(1, secondaryButton, secondaryButtonText);
    }

    private void SetupButton(int bindingIndex, Button button, TextMeshProUGUI buttonText)
    {
        // Check if this action actually has a binding slot at this index
        if (bindingIndex < actionToRebind.bindings.Count)
        {
            buttonText.text = actionToRebind.GetBindingDisplayString(bindingIndex);

            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => StartRebinding(bindingIndex, buttonText));
        }
        else
        {
            // If there is no secondary binding set up in the Input Asset, disable the button
            buttonText.text = "-";
            button.interactable = false;
        }
    }

    private void StartRebinding(int bindingIndex, TextMeshProUGUI buttonText)
    {
        buttonText.text = "Waiting...";
        primaryButton.interactable = false;
        secondaryButton.interactable = false;

        actionToRebind.Disable();

        // Pass the specific bindingIndex so Unity knows WHICH slot we are changing
        rebindingOperation = actionToRebind.PerformInteractiveRebinding(bindingIndex)
            .WithControlsExcluding("Mouse") // Optional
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

        // Only re-enable the secondary button if it actually exists in the asset
        if (actionToRebind.bindings.Count > 1)
            secondaryButton.interactable = true;

        DynamicKeybindManager.Instance.SaveUserRebinds();
    }
}