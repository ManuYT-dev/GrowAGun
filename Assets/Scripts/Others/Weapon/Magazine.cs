using UnityEngine;

[System.Serializable]
public class Magazine
{
    public int MaxAmmo { get; private set; }
    [SerializeReference] private int _ammoleft;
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

    public Bullet AmmoType { get; private set; }

    public Magazine(int maxAmmo, int startAmmo, Bullet ammoType)
    {
        this.MaxAmmo = maxAmmo;
        this.AmmoLeft = startAmmo;
        this.AmmoType = ammoType;
        Debug.Log("[i] New item created");
    }

    public Bullet? TakeBullet()
    {
        if (this.AnyAmmoLeft)
        {
            this.AmmoLeft -= 1;
            return this.AmmoType;
        } 
        return null; 
    }
    
    public bool TryTakeBullet(out Bullet value) // value is the Prefab of the bullet
    {
        value = this.TakeBullet();

        if (value != null)
        {
            Debug.Log($"Bullets left: {this.AmmoLeft}");
            return true;
        }
        return false;
    }

    public int Refill(int ammoAmount, Bullet ammoType)
    {
        if (this.AmmoType != ammoType)
        {
            Debug.LogWarning("Trying to reload the wrong Ammo type");
            return 0;
        }

        if (ammoAmount < 0)
            return 0;

        Debug.Log("[i] Ammo reloaded");
        int leftoverAmmo = (this.AmmoLeft + ammoAmount) - this.MaxAmmo; // if it is negative more ammo is trying to be reloaded than possible
        if (leftoverAmmo <= 0)
        {
            this.AmmoLeft += ammoAmount;
            return 0;
        }

        this.AmmoLeft += (ammoAmount - leftoverAmmo);
        return leftoverAmmo;
    }
}
