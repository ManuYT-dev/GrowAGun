using System; // Required for Actions
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// gemini start: I created a RebindUI_Row class and all needed prefabs with that create me the manager for the settings system

public class MasterSettingsManager : MonoBehaviour
{
    public static MasterSettingsManager Instance { get; private set; }

    public static bool isRebinding = false;

    [Header("--- UI Containers ---")]
    public Transform ContentContainer;

    [Header("--- Menu Buttons ---")]
    public Button saveButton;
    public Button backButton;

    [Header("--- Duplicate Warning UI ---")]
    public GameObject warningPanel;
    public TextMeshProUGUI warningText;
    public Button confirmWarningButton;
    public Button cancelWarningButton;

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
        new(3840, 2160),
        new(2560, 1600),
        new(2560, 1440),
        new(2160, 2160),
        new(2048, 1536),
        new(1920, 1440),
        new(1920, 1200),
        new(1920, 1080),
        new(1680, 1050),
        new(1600, 1200),
        new(1600, 1024),
        new(1600, 900),
        new(1440, 1440),
        new(1440, 1080),
        new(1440, 900),
        new(1366, 768),
        new(1360, 768),
        new(1280, 1024),
        new(1280, 800),
        new(1080, 1080)
    };

    private const string REBINDS_KEY = "UserKeybinds";
    private const string MainSceneName = "MainMenu";

    private List<string> ignoredMaps { get; } = new() { "Inventory", "UI", "General" };
    private List<string> ignoredPlayerActions { get; } = new() { "Look", };

    private float pendingFOV;
    private float pendingSens;
    private float pendingGeneral;
    private float pendingMusic;
    private float pendingSFX;
    private bool pendingFullscreen;
    private int pendingResIndex;

    private Action onWarningConfirm;
    private Action onWarningCancel;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        if (InputHandler.Controls != null)
        {
            this.inputActions = InputHandler.Controls.asset;
        }
        else
        {
            Debug.LogWarning("[w] InputHandler is not initialized yet! Make sure Init() runs before Settings Manager.");
        }

        LoadUserRebinds();

        if (saveButton != null) saveButton.onClick.AddListener(ApplyAndSaveSettings);
        if (backButton != null) backButton.onClick.AddListener(GoBack);

        // Hide the warning panel on start just in case it was left on in the editor
        if (warningPanel != null) warningPanel.SetActive(false);

        if (ContentContainer != null)
        {
            GenerateGeneralSettings();
            GenerateControlsMenu();
        }
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            // Don't let ESC close the menu if we are rebinding OR if the warning panel is open
            if (!isRebinding && (warningPanel == null || !warningPanel.activeSelf))
            {
                GoBack();
            }
        }
    }

    // ==========================================
    // 1. DUPLICATE WARNING LOGIC
    // ==========================================
    public void ShowDuplicateWarning(string keyPath, string oldActionName, Action onConfirm, Action onCancel)
    {
        warningPanel.SetActive(true);

        // Cleans up the path (e.g., changes "<Keyboard>/e" to just "E")
        string cleanKeyName = InputControlPath.ToHumanReadableString(keyPath, InputControlPath.HumanReadableStringOptions.OmitDevice);

        warningText.text = $"The key '{cleanKeyName}' is already bound to '{oldActionName.ToUpper()}'.\nDo you want to overwrite it?";

        onWarningConfirm = onConfirm;
        onWarningCancel = onCancel;

        confirmWarningButton.onClick.RemoveAllListeners();
        confirmWarningButton.onClick.AddListener(ConfirmWarning);

        cancelWarningButton.onClick.RemoveAllListeners();
        cancelWarningButton.onClick.AddListener(CancelWarning);
    }

    private void ConfirmWarning()
    {
        warningPanel.SetActive(false);
        onWarningConfirm?.Invoke();
    }

    private void CancelWarning()
    {
        warningPanel.SetActive(false);
        onWarningCancel?.Invoke();
    }

    // ==========================================
    // 2. GENERAL SETTINGS LOGIC
    // ==========================================
    private void GenerateGeneralSettings()
    {
        foreach (Transform child in this.ContentContainer)
            Destroy(child.gameObject);

        Instantiate(this.headerPrefab, this.ContentContainer).GetComponent<TextMeshProUGUI>().text = "GENERAL";

        this.pendingFOV = pendingFOV = PlayerPrefs.GetFloat(Enum_PlayerPrefs.PlayerFOV.ToString(), 90f);
        this.pendingSens = PlayerPrefs.GetFloat(Enum_PlayerPrefs.MouseSensitivity.ToString(), 30f);
        this.pendingGeneral = PlayerPrefs.GetFloat(Enum_PlayerPrefs.General_Volume.ToString(), 100f);
        this.pendingMusic = PlayerPrefs.GetFloat(Enum_PlayerPrefs.Music_Volume.ToString(), 100f);
        this.pendingSFX = PlayerPrefs.GetFloat(Enum_PlayerPrefs.SFX_Volume.ToString(), 100f);
        this.pendingFullscreen = Screen.fullScreen;

        // FOV
        GameObject fovRow = Instantiate(this.sliderRowPrefab, this.ContentContainer);
        fovRow.name = "Row_FOV";
        fovRow.GetComponentInChildren<TextMeshProUGUI>().text = "Field of View";

        Slider fovSlider = fovRow.GetComponentInChildren<Slider>();

        // Find the text object we just created
        TextMeshProUGUI fovValueText = fovSlider.transform.parent.Find("ValueText").GetComponent<TextMeshProUGUI>();

        fovSlider.minValue = 30f;
        fovSlider.maxValue = 120f;
        fovSlider.wholeNumbers = true;
        fovSlider.value = this.pendingFOV;

        // Set the text when the menu opens
        fovValueText.text = this.pendingFOV.ToString();

        fovSlider.onValueChanged.AddListener((float val) => {
            this.pendingFOV = val;
            fovValueText.text = val.ToString();
        });

        // SENSITIVITY (Do the exact same thing)
        GameObject sensRow = Instantiate(this.sliderRowPrefab, this.ContentContainer);
        sensRow.name = "Row_Sensitivity";
        sensRow.GetComponentInChildren<TextMeshProUGUI>().text = "Mouse Sensitivity";

        Slider sensSlider = sensRow.GetComponentInChildren<Slider>();
        TextMeshProUGUI sensValueText = sensSlider.transform.parent.Find("ValueText").GetComponent<TextMeshProUGUI>();

        sensSlider.minValue = 1f;
        sensSlider.maxValue = 100f;
        sensSlider.wholeNumbers = true;
        sensSlider.value = this.pendingSens;

        // Set initial text
        sensValueText.text = this.pendingSens.ToString();

        sensSlider.onValueChanged.AddListener((float val) => {
            this.pendingSens = val;
            // Update live text
            sensValueText.text = val.ToString();
        });

        // FULLSCREEN
        GameObject fsRow = Instantiate(this.toggleRowPrefab, this.ContentContainer);
        fsRow.name = "Row_Fullscreen";
        fsRow.GetComponentInChildren<TextMeshProUGUI>().text = "Fullscreen";
        Toggle fsToggle = fsRow.GetComponentInChildren<Toggle>();

        Image toggleBg = fsToggle.transform.Find("Background").GetComponent<Image>();

        fsToggle.isOn = this.pendingFullscreen;

        toggleBg.color = this.pendingFullscreen ? Color.green : Color.red;

        fsToggle.onValueChanged.AddListener((bool isFs) => {
            this.pendingFullscreen = isFs;
            toggleBg.color = isFs ? Color.green : Color.red;
        });

        // RESOLUTION
        GameObject resRow = Instantiate(this.dropdownRowPrefab, this.ContentContainer);
        resRow.name = "Row_Resolution";
        resRow.GetComponentInChildren<TextMeshProUGUI>().text = "Resolution";
        TMP_Dropdown resDropdown = resRow.GetComponentInChildren<TMP_Dropdown>();
        resDropdown.ClearOptions();

        List<string> options = new();

        // Find a fallback index just in case it's their very first time playing
        int fallbackIndex = 0;

        for (int i = 0; i < this.availableResolutions.Length; i++)
        {
            options.Add($"{this.availableResolutions[i].x} x {this.availableResolutions[i].y}");
            if (this.availableResolutions[i].x == Screen.width && this.availableResolutions[i].y == Screen.height)
            {
                fallbackIndex = i;
            }
        }

        // --- THE FIX: Load exactly what they saved last time ---
        this.pendingResIndex = PlayerPrefs.GetInt(Enum_PlayerPrefs.ResolutionIndex.ToString(), fallbackIndex);

        resDropdown.AddOptions(options);
        resDropdown.value = this.pendingResIndex;
        resDropdown.RefreshShownValue();
        resDropdown.onValueChanged.AddListener((int index) => {
            this.pendingResIndex = index;
        });

        // ==========================================
        // AUDIO SETTINGS 
        // ==========================================

        // General
        GameObject generalVolumeRow = Instantiate(this.sliderRowPrefab, this.ContentContainer);
        generalVolumeRow.name = "General_Volume";
        generalVolumeRow.GetComponentInChildren<TextMeshProUGUI>().text = "General Volume";

        Slider generalVolumeSlider = generalVolumeRow.GetComponentInChildren<Slider>();
        TextMeshProUGUI generalVolumeValueText = generalVolumeSlider.transform.parent.Find("ValueText").GetComponent<TextMeshProUGUI>();

        generalVolumeSlider.minValue = 0f;
        generalVolumeSlider.maxValue = 100f;
        generalVolumeSlider.wholeNumbers = true;
        generalVolumeSlider.value = this.pendingGeneral;

        generalVolumeValueText.text = this.pendingGeneral.ToString();

        generalVolumeSlider.onValueChanged.AddListener((float val) => {
            this.pendingGeneral = val;
            generalVolumeValueText.text = val.ToString();
        });

        // Music
        GameObject musicVolumeRow = Instantiate(this.sliderRowPrefab, this.ContentContainer);
        musicVolumeRow.name = "Music_Volume";
        musicVolumeRow.GetComponentInChildren<TextMeshProUGUI>().text = "Music Volume";

        Slider musicVolumeSlider = musicVolumeRow.GetComponentInChildren<Slider>();
        TextMeshProUGUI musicVolumeValueText = musicVolumeSlider.transform.parent.Find("ValueText").GetComponent<TextMeshProUGUI>();

        musicVolumeSlider.minValue = 0f;
        musicVolumeSlider.maxValue = 100f;
        musicVolumeSlider.wholeNumbers = true;
        musicVolumeSlider.value = this.pendingMusic;

        musicVolumeValueText.text = this.pendingMusic.ToString();

        musicVolumeSlider.onValueChanged.AddListener((float val) => {
            this.pendingMusic = val;
            musicVolumeValueText.text = val.ToString();
        });

        // SFX
        GameObject sfxVolumeRow = Instantiate(this.sliderRowPrefab, this.ContentContainer);
        sfxVolumeRow.name = "SFX_Volume";
        sfxVolumeRow.GetComponentInChildren<TextMeshProUGUI>().text = "SFX Volume";

        Slider sfxVolumeSlider = sfxVolumeRow.GetComponentInChildren<Slider>();
        TextMeshProUGUI sfxVolumeValueText = sfxVolumeSlider.transform.parent.Find("ValueText").GetComponent<TextMeshProUGUI>();

        sfxVolumeSlider.minValue = 0f;
        sfxVolumeSlider.maxValue = 100f;
        sfxVolumeSlider.wholeNumbers = true;
        sfxVolumeSlider.value = this.pendingSFX;

        sfxVolumeValueText.text = this.pendingSFX.ToString();

        sfxVolumeSlider.onValueChanged.AddListener((float val) => {
            this.pendingSFX = val;
            sfxVolumeValueText.text = val.ToString();
        });
    }

    // ==========================================
    // 3. CONTROLS LOGIC
    // ==========================================
    private void GenerateControlsMenu()
    {
        foreach (InputActionMap map in this.inputActions.actionMaps)
        {
            if (map == null || this.ignoredMaps.Contains(map.name))
                continue;

            Instantiate(this.headerPrefab, this.ContentContainer).GetComponent<TextMeshProUGUI>().text = map.name.ToUpper();

            foreach (InputAction action in map.actions)
            {
                if (action.bindings.Count == 0)
                    continue;

                if (this.ignoredPlayerActions.Contains(action.name))
                    continue;

                bool isComposite = false;
                for (int i = 0; i < action.bindings.Count; i++)
                {
                    if (action.bindings[i].isComposite)
                    {
                        isComposite = true;
                        break;
                    }
                }

                if (isComposite)
                {
                    int pcCompositeStart = -1;
                    for (int i = 0; i < action.bindings.Count; i++)
                    {
                        if (action.bindings[i].isComposite)
                        {
                            if (i + 1 < action.bindings.Count && action.bindings[i + 1].isPartOfComposite)
                            {
                                string partPath = action.bindings[i + 1].path;
                                if (string.IsNullOrEmpty(partPath) || partPath.Contains("<Keyboard>") || partPath.Contains("<Mouse>"))
                                {
                                    pcCompositeStart = i;
                                    break;
                                }
                            }
                        }
                    }

                    if (pcCompositeStart != -1)
                    {
                        List<string> processedParts = new();

                        for (int i = pcCompositeStart + 1; i < action.bindings.Count; i++)
                        {
                            if (action.bindings[i].isPartOfComposite)
                            {
                                string partName = action.bindings[i].name;

                                if (!processedParts.Contains(partName))
                                {
                                    processedParts.Add(partName);
                                    GameObject rowObj = Instantiate(this.rebindRowPrefab, this.ContentContainer);

                                    rowObj.GetComponent<RebindUI_Row>().InitializeComposite(action, partName);
                                }
                            }
                            else break;
                        }
                    }
                }
                else
                {
                    GameObject rowObj = Instantiate(this.rebindRowPrefab, this.ContentContainer);
                    rowObj.GetComponent<RebindUI_Row>().Initialize(action);
                }
            }
        }
    }

    // ==========================================
    // 4. MASTER SAVE & BACK LOGIC
    // ==========================================
    public void ApplyAndSaveSettings()
    {
        Vector2Int selectedRes = availableResolutions[this.pendingResIndex];
        FullScreenMode mode;

        if (this.pendingFullscreen)
        {
            mode = FullScreenMode.ExclusiveFullScreen;
        }
        else
        {
            mode = FullScreenMode.Windowed;
        }

        if (GlobalVariables.Instance != null)
        {
            GlobalVariables.Instance.FOV = this.pendingFOV;
            GlobalVariables.Instance.DPI = this.pendingSens;
        }

        Screen.SetResolution(selectedRes.x, selectedRes.y, mode);

        PlayerPrefs.SetFloat(Enum_PlayerPrefs.PlayerFOV.ToString(), this.pendingFOV);
        PlayerPrefs.SetFloat(Enum_PlayerPrefs.MouseSensitivity.ToString(), this.pendingSens);
        PlayerPrefs.SetFloat(Enum_PlayerPrefs.General_Volume.ToString(), this.pendingGeneral);
        PlayerPrefs.SetFloat(Enum_PlayerPrefs.Music_Volume.ToString(), this.pendingMusic);
        PlayerPrefs.SetFloat(Enum_PlayerPrefs.SFX_Volume.ToString(), this.pendingSFX);
        PlayerPrefs.SetInt(Enum_PlayerPrefs.ResolutionIndex.ToString(), this.pendingResIndex);
        PlayerPrefs.Save();

        SaveUserRebinds();

        Debug.Log("All Settings Applied and Saved!");
    }

    public void GoBack()
    {
        this.LoadUserRebinds();
        SceneManager.UnloadSceneAsync(this.gameObject.scene);

        if (SceneManager.sceneCount == 0)
        {
            SceneManager.LoadSceneAsync(MasterSettingsManager.MainSceneName);
        }
    }

    public void SaveUserRebinds()
    {
        string rebinds = this.inputActions.SaveBindingOverridesAsJson();
        PlayerPrefs.SetString(MasterSettingsManager.REBINDS_KEY, rebinds);
        PlayerPrefs.Save();

        if (AudioManager.instance != null)
            AudioManager.instance.UpdateVolumes();
    }

    private void LoadUserRebinds()
    {
        if (PlayerPrefs.HasKey(MasterSettingsManager.REBINDS_KEY))
        {
            string rebinds = PlayerPrefs.GetString(REBINDS_KEY);
            this.inputActions.LoadBindingOverridesFromJson(rebinds);
        }
    }
}
// gemini end
