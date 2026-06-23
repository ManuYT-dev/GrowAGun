using Newtonsoft.Json;
using System.Collections.Generic;
using UnityEngine;

// Gemini: Rework my GlobalVariables so that they show up in the inspector
public class GlobalVariables : BaseBehaviour
{
    public static GlobalVariables Instance { get; private set; }

    #region Variables
    [Header("General")]
    public float Gravity = 9.81f;
    public string PauseMenuName = "PauseMenu";

    public HashSet<GroundSeed> GroundSeeds = new();
    public GameManager? gameManager;

    [Header("Player")]
    public float DefaultSpeedPlayer = 8f;
    public float DefaultSpeedSkateboard = 10f;
    public float CurrentSpeed = 8f;
    public float JumpHeight = 1f;
    [HideInInspector] public List<SerializableVector3> SerializeSpawnpoints;

    [Header("Cameras")]
    public Camera TPCamera;
    public Camera FPCamera;
    public Camera ItemCamera;
    public Camera ScopeCamera;
    public Camera CurrentCamera;

    [Header("Items")]
    [SerializeField] public bool scoopingGun;
    #endregion

    #region Serialize Variables
    public int CurrentSpawnIDX = 0;

    private bool skateboardUsed;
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

    public bool InPauseMenu = false;

    public Dictionary<BulletType, AmmoStack[]> AmmoReserves;
    public Dictionary<BulletType, int> SelectedAmmoIndices { get; private set; }
    #endregion

    #region Properties
    private bool _inUI = false;
    public bool InUI
    {
        get
        {
            return _inUI;
        }
        set
        {
            _inUI = value;
            Player.MouseLock(!_inUI);
        }
    }

    private float _basedpi;
    public float BaseDPI
    {
        get => _basedpi;
        set => _basedpi = value;
    }

    private float _scopedpi;
    public float ScopeDPI
    {
        get => _scopedpi;
        set => _scopedpi = value;
    }

    private float _fov;
    public float FOV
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

    private List<Vector3> _spawnpoints;
    public List<Vector3> Spawnpoints
    {
        get
        {
            return _spawnpoints;
        }
        set
        {
            _spawnpoints = value;

            if (this.SerializeSpawnpoints != null)
                this.SerializeSpawnpoints.Clear();
            else
                this.SerializeSpawnpoints = new List<SerializableVector3>();

            foreach (Vector3 vector3 in _spawnpoints)
            {
                this.SerializeSpawnpoints.Add(new(vector3));
            }
        }
    }

    public JsonSerializerSettings Settings { get; private set; } = new()
    {
        TypeNameHandling = TypeNameHandling.Auto,
        Formatting = Formatting.Indented,
    };
    #endregion

    #region Unity Functions
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }
        else
        {
            Instance = this;
        }

        this.BaseDPI = PlayerPrefs.GetFloat(Enum_PlayerPrefs.MouseSensitivity.ToString(), 15);
        this.ScopeDPI = PlayerPrefs.GetFloat(Enum_PlayerPrefs.ScopeSensitivity.ToString(), 10);

        if (this.SerializeSpawnpoints != null && this.SerializeSpawnpoints.Count > 0)
        {
            this.Spawnpoints.Clear();

            foreach (SerializableVector3 serializableVector3 in this.SerializeSpawnpoints)
            {
                this.Spawnpoints.Add(serializableVector3.ToVector3());
            }
        }
        else
        {
            this.Spawnpoints = new() {
                new (242.976f, 10.63f, 256.943f),
                new (85f, 11.196f, -111.495f),
                new(202.5366f, 10.506f, 173.166f),
                new(-224.227f, 9.31f, 377.195f),
                new(423.42f, 14.71f, 0f)
            };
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

        if (this.FPCamera != null)
        {
            this.ItemCamera = this.FPCamera.transform.Find("ItemCamera").GetComponent<Camera>();
        }

        this.SkateboardUsed = this.SkateboardUsed ? this.SkateboardUsed : false;
        this.FOV = PlayerPrefs.GetFloat(Enum_PlayerPrefs.PlayerFOV.ToString(), 90);

        this.InitializeAmmo();

        Serializer.Load();
    }
    #endregion

    #region Public Functions
    public void SetAmmoIndex(BulletType type, int targetIndex)
    {
        if (this.AmmoReserves != null && this.AmmoReserves.TryGetValue(type, out AmmoStack[] stacks))
        {
            int maxIndex = Mathf.Max(0, stacks.Length - 1);
            int safeIndex = Mathf.Clamp(targetIndex, 0, maxIndex);
            this.SelectedAmmoIndices[type] = safeIndex;
        }
        else
        {
            this.SelectedAmmoIndices[type] = 0;
        }
    }

    public void Load(GlobalVariablesSerialize globalVariablesSerialize)
    {
        this.CurrentSpeed = globalVariablesSerialize.CurrentSpeed;
        this.SkateboardUsed = globalVariablesSerialize.SkateboardUsed;
        this.CurrentSpawnIDX = globalVariablesSerialize.currentSpawnpoint;
        this.AmmoReserves = globalVariablesSerialize.AmmoReserves;
        this.SelectedAmmoIndices = globalVariablesSerialize.SelectedAmmoIndices;
    }
    #endregion

    #region Private Functions
    private void InitializeAmmo()
    {
        if (this.AmmoReserves == null)
        {
            // Gemini how to iterate over a enum:
            // foreach (BulletType type in System.Enum.GetValues(typeof(BulletType)))
            // Gemini end
            this.AmmoReserves = new();
            this.SelectedAmmoIndices = new();

            foreach (BulletType type in System.Enum.GetValues(typeof(BulletType)))
            {
                if (type == BulletType.Null)
                    continue;

                if (!IDToBullet.TryGetBulletsByType(type, out BulletScriptable[] bullets))
                {
                    Debug.LogWarning($"[w] No BulletScriptables exist for type {type}");
                    continue;
                }

                AmmoStack[] ammoStacks = new AmmoStack[bullets.Length];
                for (int i = 0; i < bullets.Length; i++)
                {
                    ammoStacks[i] = new AmmoStack(0, bullets[i].bulletID);
                }

                this.AmmoReserves[type] = ammoStacks;
                this.SelectedAmmoIndices[type] = 0;

            }
        }
    }
    #endregion
}