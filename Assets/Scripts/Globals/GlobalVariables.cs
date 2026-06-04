using Newtonsoft.Json;
using System.Collections.Generic;
using UnityEngine;

// Gemini: Rework my GlobalVariables so that they show up in the inspector
public class GlobalVariables : BaseBehaviour
{
    public static GlobalVariables Instance { get; private set; }

    [Header("General")]
    [JsonIgnore][SerializeReference] private float _dpi;
    [JsonIgnore] public float DPI
    {
        get => _dpi;
        set => _dpi = value;
    }

    [JsonIgnore] private float _fov;
    [JsonIgnore] public float FOV
    {
        get => _fov;
        set
        {
            _fov = Mathf.Clamp(value, 30, 120);

            if (this.TPCamera != null)
                this.TPCamera.fieldOfView = _fov;

            if (this.FPCamera != null)
                this.FPCamera.fieldOfView = _fov;
        }
    }

    [Header("General")]
    public float Gravity = 9.81f;
    public string PauseMenuName = "PauseMenu";
    public bool InUI = false;
    public HashSet<GroundSeed> GroundSeeds = new();
    public GameManager? gameManager;

    [Header("Player")]
    public float DefaultSpeedPlayer = 11f;
    public float DefaultSpeedSkateboard = 10f;
    public float JumpHeight = 3f;
    public float CurrentSpeed = 10f;
    public float Money = 100f;

    [Header("Cameras")]
    public Camera TPCamera;
    public Camera FPCamera;
    public Camera ScopeCamera;
    public Camera CurrentCamera;

    [Header("Items")]
    [SerializeField] private bool skateboardUsed;

    public JsonSerializerSettings Settings { get; private set; } = new()
    {
        TypeNameHandling = TypeNameHandling.Auto,
        Formatting = Formatting.Indented,
        Converters = new List<JsonConverter> { new GlobalItemConverter() }
    };

    public bool SkateboardUsed
    {
        get
        {
            return skateboardUsed;
        }
        set
        {
            if (!this.didStart) return;
            skateboardUsed = value;
            if (value)
            {
                this.FPCamera.enabled = false;
                this.TPCamera.enabled = true;
                this.CurrentCamera = this.TPCamera;
            }
            else
            {
                this.FPCamera.enabled = true;
                this.TPCamera.enabled = false;
                this.CurrentCamera = this.FPCamera;
            }
        }
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
            this.DPI = PlayerPrefs.GetFloat("MouseSensitivity", 15);
        }
        Debug.Log("[i] GlobalVariables initialized");
    }

    private void Start()
    {
        if (this.TPCamera == null)
            this.TPCamera = GameObject.FindGameObjectWithTag("TPC").GetComponent<Camera>();
        else
            Debug.LogWarning("[w] TPCamera could not be found");

        if (this.FPCamera == null)
            this.FPCamera = GameObject.FindGameObjectWithTag("FPC").GetComponent<Camera>();
        else
            Debug.LogWarning("[w] FPCamera could not be found");

        this.SkateboardUsed = this.SkateboardUsed ? this.SkateboardUsed : false;
        this.FOV = PlayerPrefs.GetFloat("PlayerFOV", 90);

        Serializer.Load();
    }
}