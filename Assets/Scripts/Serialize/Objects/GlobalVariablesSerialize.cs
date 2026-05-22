using System.Collections.Generic;
using System.IO;
using UnityEngine;

[System.Serializable]
public class GlobalVariablesSerialize
{
    public float DPI;
    public float Money;
    public float CurrentSpeed;
    public bool SkateboardUsed;

    public GlobalVariablesSerialize()
    {
        this.DPI = GlobalVariables.Instance.DPI;
        this.Money = GlobalVariables.Instance.Money;
        this.CurrentSpeed = GlobalVariables.Instance.CurrentSpeed;
        this.SkateboardUsed = GlobalVariables.Instance.SkateboardUsed;
    }

    public void UpdateValues()
    {
        GlobalVariables.Instance.DPI = this.DPI;
        GlobalVariables.Instance.Money = this.Money;
        GlobalVariables.Instance.CurrentSpeed = this.CurrentSpeed;
        GlobalVariables.Instance.SkateboardUsed = this.SkateboardUsed;
    }
}
