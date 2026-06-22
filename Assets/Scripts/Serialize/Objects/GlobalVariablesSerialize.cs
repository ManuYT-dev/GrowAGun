using System.Collections.Generic;

[System.Serializable]
public class GlobalVariablesSerialize
{
    public bool SkateboardUsed = false;
    public int currentSpawnpoint = 0;
    public float CurrentSpeed = 10;
    public Dictionary<BulletType, AmmoStack[]> AmmoReserves;
    public Dictionary<BulletType, int> SelectedAmmoIndices;

    public GlobalVariablesSerialize()
    {
        this.CurrentSpeed = GlobalVariables.Instance.CurrentSpeed;
        this.SkateboardUsed = GlobalVariables.Instance.SkateboardUsed;
        this.currentSpawnpoint = GlobalVariables.Instance.CurrentSpawnIDX;
        this.AmmoReserves = GlobalVariables.Instance.AmmoReserves;
        this.SelectedAmmoIndices = GlobalVariables.Instance.SelectedAmmoIndices;
    }
    
    public void UpdateValues()
    {
        GlobalVariables.Instance.Load(this);
    }
}
