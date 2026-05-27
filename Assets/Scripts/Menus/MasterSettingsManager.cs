using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MasterSettingsManager : MonoBehaviour
{
    public static MasterSettingsManager Instance { get; private set; }

    // Traffic light to prevent ESC from closing the menu while rebinding a key
    public static bool isRebinding = false;

    [Header("--- UI Containers ---")]
    public Transform ContentContainer;

    [Header("--- Menu Buttons ---")]
    public Button saveButton;
    public Button backButton;

    [Header("--- General UI Prefabs ---")]
    public GameObject sliderRowPrefab;
    public GameObject toggleRowPrefab;
    public GameObject dropdownRowPrefab;

    [Header("--- Controls UI Prefabs ---")]
    public GameObject headerPrefab;
    public GameObject rebindRowPrefab;

    [Header("--- Data & Assets ---")]
    public InputActionAsset inputActions;
    public Vector2Int[] availableResolutions = new Vector2Int[]
    {
        new Vector2Int(1920, 1080),
        new Vector2Int(2560, 1440),
        new Vector2Int(1280, 720)
    };

    private const string REBINDS_KEY = "UserKeybinds";
    private string MainSceneName = "MainMenu";

    // --- Temporary Variables for Deferred Saving ---
    private float pendingFOV;
    private float pendingSens;
    private bool pendingFullscreen;
    private int pendingResIndex;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        LoadUserRebinds();

        if (saveButton != null) saveButton.onClick.AddListener(ApplyAndSaveSettings);
        if (backButton != null) backButton.onClick.AddListener(GoBack);

        if (ContentContainer != null)
        {
            GenerateGeneralSettings();
            GenerateControlsMenu();
        }
    }

    private void Update()
    {
        // Listen for the ESC key using the new Input System
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            // Only go back if we aren't currently trying to bind a key
            if (!isRebinding)
            {
                GoBack();
            }
        }
    }

    // ==========================================
    // 1. GENERAL SETTINGS LOGIC
    // ==========================================
    private void GenerateGeneralSettings()
    {
        foreach (Transform child in ContentContainer) Destroy(child.gameObject);

        Instantiate(headerPrefab, ContentContainer).GetComponent<TextMeshProUGUI>().text = "GENERAL";

        pendingFOV = Camera.main != null ? Camera.main.fieldOfView : 90f;
        pendingSens = PlayerPrefs.GetFloat("MouseSensitivity", 800f);
        pendingFullscreen = Screen.fullScreen;

        // --- FIELD OF VIEW ---
        GameObject fovRow = Instantiate(sliderRowPrefab, ContentContainer);
        fovRow.name = "Row_FOV";
        fovRow.GetComponentInChildren<TextMeshProUGUI>().text = "Field of View";
        Slider fovSlider = fovRow.GetComponentInChildren<Slider>();
        fovSlider.minValue = 60f;
        fovSlider.maxValue = 120f;
        fovSlider.wholeNumbers = true;
        fovSlider.value = pendingFOV;
        fovSlider.onValueChanged.AddListener((float val) => { pendingFOV = val; });

        // --- SENSITIVITY ---
        GameObject sensRow = Instantiate(sliderRowPrefab, ContentContainer);
        sensRow.name = "Row_Sensitivity";
        sensRow.GetComponentInChildren<TextMeshProUGUI>().text = "Mouse Sensitivity";
        Slider sensSlider = sensRow.GetComponentInChildren<Slider>();
        sensSlider.minValue = 100f;
        sensSlider.maxValue = 3200f;
        sensSlider.wholeNumbers = true;
        sensSlider.value = pendingSens;
        sensSlider.onValueChanged.AddListener((float val) => { pendingSens = val; });

        // --- FULLSCREEN ---
        GameObject fsRow = Instantiate(toggleRowPrefab, ContentContainer);
        fsRow.name = "Row_Fullscreen";
        fsRow.GetComponentInChildren<TextMeshProUGUI>().text = "Fullscreen";
        Toggle fsToggle = fsRow.GetComponentInChildren<Toggle>();
        fsToggle.isOn = pendingFullscreen;
        fsToggle.onValueChanged.AddListener((bool isFs) => { pendingFullscreen = isFs; });

        // --- RESOLUTION ---
        GameObject resRow = Instantiate(dropdownRowPrefab, ContentContainer);
        resRow.name = "Row_Resolution";
        resRow.GetComponentInChildren<TextMeshProUGUI>().text = "Resolution";
        TMP_Dropdown resDropdown = resRow.GetComponentInChildren<TMP_Dropdown>();
        resDropdown.ClearOptions();

        List<string> options = new List<string>();
        pendingResIndex = 0;

        for (int i = 0; i < availableResolutions.Length; i++)
        {
            options.Add($"{availableResolutions[i].x} x {availableResolutions[i].y}");
            if (availableResolutions[i].x == Screen.width && availableResolutions[i].y == Screen.height)
            {
                pendingResIndex = i;
            }
        }

        resDropdown.AddOptions(options);
        resDropdown.value = pendingResIndex;
        resDropdown.RefreshShownValue();
        resDropdown.onValueChanged.AddListener((int index) => { pendingResIndex = index; });
    }
    // ==========================================
    // 2. CONTROLS LOGIC
    // ==========================================
    private void GenerateControlsMenu()
    {
        foreach (InputActionMap map in inputActions.actionMaps)
        {
            Instantiate(headerPrefab, ContentContainer).GetComponent<TextMeshProUGUI>().text = map.name.ToUpper();

            foreach (InputAction action in map.actions)
            {
                if (action.bindings.Count == 0) continue;

                if (action.bindings[0].isComposite)
                {
                    for (int i = 1; i < action.bindings.Count; i++)
                    {
                        if (action.bindings[i].isPartOfComposite)
                        {
                            string path = action.bindings[i].path;

                            // PC FILTER: Only spawn a row if it is a Keyboard or Mouse composite part
                            if (!string.IsNullOrEmpty(path) && (path.Contains("<Keyboard>") || path.Contains("<Mouse>")))
                            {
                                GameObject rowObj = Instantiate(rebindRowPrefab, ContentContainer);
                                rowObj.GetComponent<RebindUI_Row>().InitializeComposite(action, i);
                            }
                        }
                        else break;
                    }
                }
                else
                {
                    GameObject rowObj = Instantiate(rebindRowPrefab, ContentContainer);
                    rowObj.GetComponent<RebindUI_Row>().Initialize(action);
                }
            }
        }
    }

    // ==========================================
    // 3. MASTER SAVE & BACK LOGIC
    // ==========================================
    public void ApplyAndSaveSettings()
    {
        if (Camera.main != null) Camera.main.fieldOfView = pendingFOV;

        Vector2Int selectedRes = availableResolutions[pendingResIndex];
        Screen.SetResolution(selectedRes.x, selectedRes.y, pendingFullscreen);

        PlayerPrefs.SetFloat("MouseSensitivity", pendingSens);
        PlayerPrefs.Save();

        SaveUserRebinds();

        Debug.Log("All Settings Applied and Saved!");
    }

    public void GoBack()
    {
        LoadUserRebinds();
        SceneManager.UnloadSceneAsync(gameObject.scene);

        if (SceneManager.sceneCount == 0)
        {
            SceneManager.LoadSceneAsync(MainSceneName);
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