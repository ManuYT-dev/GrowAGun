using Newtonsoft.Json;

[System.Serializable]
public readonly struct AmmoStack
{
    public readonly int Bullets;
    public readonly BulletID bulletID;
    [JsonIgnore] public readonly BulletScriptable bulletScriptable;

    [JsonConstructor]
    public AmmoStack(int bullets, BulletID bulletID)
    {
        this.Bullets = bullets;
        this.bulletID = bulletID;
        this.bulletScriptable = IDToBullet.GetBulletByID(this.bulletID);
    }
}
