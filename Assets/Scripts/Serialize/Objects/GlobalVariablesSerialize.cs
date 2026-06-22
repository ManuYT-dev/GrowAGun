[System.Serializable]
public class GlobalVariablesSerialize
{
    public float DPI;
    public float Money;
    public float CurrentSpeed;
    public bool SkateboardUsed;

    public GlobalVariablesSerialize()
    {
        //this.CurrentSpeed = GlobalVariables.Instance.CurrentSpeed;
        //this.SkateboardUsed = GlobalVariables.Instance.SkateboardUsed;
    }

    public void UpdateValues()
    {
        GlobalVariables.Instance.CurrentSpeed = this.CurrentSpeed;
        GlobalVariables.Instance.SkateboardUsed = this.SkateboardUsed;
    }
}
