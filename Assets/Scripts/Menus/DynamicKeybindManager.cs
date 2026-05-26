using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class DynamicKeybindManager : MonoBehaviour
{
    public static DynamicKeybindManager Instance { get; private set; }

    [Header("Input Settings")]
    public InputActionAsset inputActions; // Drag your Input Actions file here

    [Header("UI References")]
    public Transform contentContainer; // Drag the 'Content' object from your Scroll View here
    public GameObject headerPrefab;    // Drag your Header Text prefab here
    public GameObject rebindRowPrefab; // Drag your Rebind Row prefab here

    private const string REBINDS_KEY = "UserKeybinds";

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        LoadUserRebinds();
        GenerateMenu();
    }

    private void GenerateMenu()
    {
        foreach (Transform child in contentContainer)
        {
            Destroy(child.gameObject);
        }

        foreach (InputActionMap map in inputActions.actionMaps)
        {
            GameObject headerObj = Instantiate(headerPrefab, contentContainer);
            headerObj.GetComponent<TextMeshProUGUI>().text = map.name.ToUpper();

            foreach (InputAction action in map.actions)
            {
                if (action.bindings[0].isComposite) continue;

                GameObject rowObj = Instantiate(rebindRowPrefab, contentContainer);
                RebindUI_Row rowScript = rowObj.GetComponent<RebindUI_Row>();

                rowScript.Initialize(action);
            }
        }
    }

    public void SaveUserRebinds()
    {
        string rebinds = inputActions.SaveBindingOverridesAsJson();
        PlayerPrefs.SetString(REBINDS_KEY, rebinds);
        PlayerPrefs.Save();
    }

    private void LoadUserRebinds()
    {
        if (PlayerPrefs.HasKey(REBINDS_KEY))
        {
            string rebinds = PlayerPrefs.GetString(REBINDS_KEY);
            inputActions.LoadBindingOverridesFromJson(rebinds);
        }
    }
}