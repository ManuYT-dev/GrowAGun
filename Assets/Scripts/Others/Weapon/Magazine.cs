using System.Linq;
using UnityEngine;

[System.Serializable]
public class Magazine: Attachment
{
    public int MaxAmmo { get; private set; }
    public float ReloadTimeMultiplier { get; private set; }
    public BulletScriptable CurrentBullet { get; private set; }
    public BulletType AllowedBulletType { get; private set; }

    public int AmmoLeft { 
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

    public bool AnyAmmoLeft
    {
        get
        {
            return _ammoleft > 0;
        }
    }

    public bool MagazineFull
    {
        get
        {
            return this.MaxAmmo == this.AmmoLeft;
        }
    }

    [SerializeField] private int _ammoleft;

    public Magazine(MagazineScriptable magazineScriptable): base(magazineScriptable)
    {
        this.Instantiate(magazineScriptable);
    }

    public Magazine(MagazineScriptable magazineScriptable, WorldItem worldItem): base(magazineScriptable, worldItem)
    {
        this.Instantiate(magazineScriptable);
    }

    public BulletScriptable? TakeBullet()
    {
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

    private void Instantiate(MagazineScriptable magazineScriptable)
    {
        this.MaxAmmo = magazineScriptable.MaxAmmo;
        this.AmmoLeft = magazineScriptable.startingAmmo;
        this.ReloadTimeMultiplier = magazineScriptable.reloadTimeMultiplier;
        this.AllowedBulletType = magazineScriptable.allowedBulletType;
        Debug.Log("[i] New item created");
    }
}
