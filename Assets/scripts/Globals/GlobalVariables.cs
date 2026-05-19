using UnityEngine;
public class GlobalVariables
{
    static public float Gravity { get; private set; } = 9.81f;
    static public float DefaultSpeedPlayer { get; private set; } = 11f;
    static public float Jumpheight { get; private set; } = 3;
    static public float DefaultSpeedSkateboard { get; private set; } = 10f;
    static public float CurrentSpeed = 10f;
    static public float DPI { get; private set; } = 15f;
    static public bool SkateboardUsed = false;
    static public Camera TPCamera = GameObject.FindGameObjectWithTag("TPC").GetComponent<Camera>();
    static public Camera FPCamera = GameObject.FindGameObjectWithTag("FPC").GetComponent<Camera>();
    static public Camera ScopeCamera;
    static public Camera CurrentCamera;
    static public float Money = 100f;
    static public float DefaultSpeed { get; private set; } = 5;
}
