using UnityEngine;

public class GlobalVariables
{
    static public float Gravity { get; private set; } = 9.81f;
    static public float DefaultSpeed { get; private set; } = 5;
    static public float Jumpheight { get; private set; } = 3;
    static public float DPI = 15;
    static public Camera TPCamera;
}
