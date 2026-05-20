using System.Collections.Generic;
using UnityEngine;

// Gemini: Rework my GlobalVariables so that they show up in the inspector
public class GlobalVariables : MonoBehaviour
{
    public static GlobalVariables Instance { get; private set; }

    [Header("General")]
    public float Gravity = 9.81f;
    public float DPI = 15f;
    public float Money = 100f;
    public List<GroundSeed> GroundSeeds = new List<GroundSeed>();
    public GameManager gameManager;

    [Header("Player")]
    public float DefaultSpeedPlayer = 11f;
    public float DefaultSpeedSkateboard = 10f;
    public float JumpHeight = 3f;
    public float CurrentSpeed = 10f;

    [Header("Cameras")]
    public Camera TPCamera;
    public Camera FPCamera;
    public Camera ScopeCamera;
    public Camera CurrentCamera;

    [Header("Items")]
    public bool SkateboardUsed = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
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
    }
}