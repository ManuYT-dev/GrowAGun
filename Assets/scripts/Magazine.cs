using UnityEngine;

public class Magazine
{
    public int MaxAmmo { get; private set; }
    private int _ammoleft;
    public int AmmoLeft { 
        get
        {
            return _ammoleft;
        }
        set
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

    public GameObject AmmoPrefab { get; private set; }

    public Magazine(int maxAmmo, int startAmmo, GameObject ammoType)
    {
        this.MaxAmmo = maxAmmo;
        this.AmmoLeft = startAmmo;
        this.AmmoPrefab = ammoType;
    }

    public GameObject? TakeBullet()
    {
        if (this.AnyAmmoLeft)
        {
            this.AmmoLeft -= 1;
            return this.AmmoPrefab;
        } 
        return null; 
    }
    
    public bool TryTakeBullet(out GameObject value) // value is the Prefab of the bullet
    {
        value = this.TakeBullet();

        if (value != null)
        {
            Debug.Log($"Bullets left: {this.AmmoLeft}");
            return true;
        }
        return false;
    }

    public int Refill(int ammoAmount, GameObject ammoType)
    {
        if (this.AmmoPrefab != ammoType)
        {
            Debug.LogWarning("Trying to reload the wrong Ammo type");
            return 0;
        }

        int reloadedAmmo = (this.AmmoLeft + ammoAmount) - this.MaxAmmo; // if it is negative more ammo is trying to be reloaded than possible
        if (reloadedAmmo <= 0)
        {
            this.AmmoLeft += ammoAmount;
            return 0;
        }

        this.AmmoLeft += (ammoAmount - reloadedAmmo);
        return reloadedAmmo;
    }
}
