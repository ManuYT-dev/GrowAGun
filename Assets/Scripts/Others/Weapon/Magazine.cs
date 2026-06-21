using Newtonsoft.Json;
using UnityEngine;

[System.Serializable]
public class Magazine: Attachment
{
    [JsonIgnore] public int MaxAmmo { get; private set; }
    [JsonIgnore] public float ReloadTimeMultiplier { get; private set; }
    [JsonIgnore] public BulletScriptable CurrentBullet { get; private set; }
    [JsonIgnore] public BulletType AllowedBulletType { get; private set; }
    [JsonIgnore] public int AmmoLeft { 
        get
        {
            return _ammoleft;
        }
        private set
        {
            if (value > MaxAmmo)
            {
                Debug.LogWarning("Trying to add more ammo than possible");
                _ammoleft = MaxAmmo;
            }
            else
            {
                _ammoleft = value;
            }
        }
    }

    [JsonIgnore]
    public bool AnyAmmoLeft
    {
        get
        {
            return _ammoleft > 0;
        }
    }

    [JsonIgnore]
    public bool MagazineFull
    {
        get
        {
            return this.MaxAmmo == this.AmmoLeft;
        }
    }

    [JsonProperty] [SerializeField] private int _ammoleft;
    [JsonProperty] private BulletID currentBulletID
    {
        get => this.CurrentBullet != null ? this.CurrentBullet.bulletID : BulletID.Null;
        set => this.CurrentBullet = IDToBullet.GetBulletByID(value);
    }

    #region Inits
    public Magazine(): base() { }

    public Magazine(MagazineScriptable magazineScriptable): base(magazineScriptable)
    {
        this.Instantiate(magazineScriptable);
    }

    public Magazine(MagazineScriptable magazineScriptable, WorldItem worldItem): base(magazineScriptable, worldItem)
    {
        this.Instantiate(magazineScriptable);
    }

    private void Instantiate(MagazineScriptable magazineScriptable)
    {
        this.MaxAmmo = magazineScriptable.MaxAmmo;
        this.AmmoLeft = magazineScriptable.startingAmmo;
        this.ReloadTimeMultiplier = magazineScriptable.reloadTimeMultiplier;
        this.AllowedBulletType = magazineScriptable.allowedBulletType;
        Debug.Log("[i] New item created");
    }
#endregion

    public BulletScriptable? TakeBullet()
    {
        if (this.CurrentBullet == null)
        {
            Debug.LogWarning("[w] CurrentBullet isn´t set in the magazine");
            return null;
        }

        if (this.AnyAmmoLeft)
        {
            this.AmmoLeft -= 1;
            return this.CurrentBullet;
        }
        return null; 
    }
    
    public bool TryTakeBullet(out BulletScriptable value) // value is the Prefab of the bullet
    {
        value = this.TakeBullet();
        return value != null;
    }

    public int Refill(int ammoAmount, BulletScriptable ammoType)
    {
        if (ammoAmount < 0)
            return 0;

        // If not in allowed bullets
        if (this.AllowedBulletType != ammoType.bulletType)
        {
            Debug.LogWarning("[w] Trying to add a Bullet that doesn´t fit in the Magazine");
            return ammoAmount;
        }

        // If currentBullet isn´t ammoType and the currentBullet is not null
        if (this.CurrentBullet != null && this.CurrentBullet != ammoType)
        {
            Debug.LogWarning("[w] Trying to reload the wrong Ammo type");
            return ammoAmount;
        }

        Debug.Log("[i] Ammo reloaded");
        this.CurrentBullet = ammoType;
        int leftoverAmmo = (this.AmmoLeft + ammoAmount) - this.MaxAmmo; // if it is negative more ammo is trying to be reloaded than possible        this.CurrentBullet = ammoType;

        if (leftoverAmmo <= 0)
        {
            this.AmmoLeft += ammoAmount;
            return 0;
        }

        this.AmmoLeft = this.MaxAmmo;
        return leftoverAmmo;
    }

    #region Overrides
    public override void Load(ItemScriptable baseData, WorldItem targetWorldItem = null)
    {
        base.Load(baseData, targetWorldItem);
        int ammoLeft = this.AmmoLeft;

        if (baseData is MagazineScriptable magazineScriptable)
        {
            this.Instantiate(magazineScriptable);
            this.AmmoLeft = ammoLeft;
        }
    }
    #endregion
}
