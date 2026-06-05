using Newtonsoft.Json;
using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
public class Weapon : Item
{
    [Header("Weapon Settings")]
    [JsonIgnore] [SerializeField] public LayerMask hitLayers = Physics.AllLayers; // Gemini Start: Wie kann ich nach bestimmten hitLayern filtern
    [JsonIgnore] [SerializeField] protected float shootInterval;

    [JsonIgnore] [SerializeReference] public Magazine magazine;
    [JsonIgnore] [SerializeReference] private Transform bulletSpawn;

    // Class settings
    private int AmmoCount = -1;
    [JsonProperty] public int currentAmmoCount
    {
        get
        {
            return this.magazine != null ? this.magazine.AmmoLeft : -1;
        }
        private set
        {
            AmmoCount = value;

            if (this.magazine != null && value != -1)
            {
                this.magazine = new Magazine(this.magazine.MaxAmmo, value, this.magazine.AmmoType);
            }
        }
    }

    [JsonIgnore] public bool fullAuto { get; private set; }
    [JsonIgnore] public bool ReadyToShot => this.lastShoot + this.shootInterval <= Time.time;
    [JsonIgnore] public Dictionary<AttachmentType, Attachment> equippedAttachments { get; private set; } = new();
    [JsonIgnore] private float lastShoot = float.MinValue;
    [JsonIgnore] private Object Flash;
    [JsonIgnore] private WeaponScriptable weaponScriptable;

    protected Weapon(): base() { }

    public Weapon(ItemScriptable itemScriptable): base(itemScriptable)
    {
        this.Setup(itemScriptable);
    }

    public Weapon(ItemScriptable itemScriptable, WorldItem worldItem): base(itemScriptable, worldItem)
    {
        this.Setup(itemScriptable);
    }

    private void Setup(ItemScriptable itemScriptable)
    {
        this.weaponScriptable = itemScriptable as WeaponScriptable;

        if (weaponScriptable != null)
        {
            this.fullAuto = this.weaponScriptable.fullAuto;
            this.shootInterval = this.weaponScriptable.shootInterval;
            this.magazine = this.weaponScriptable.magazine;
            this.Flash = this.weaponScriptable.Flash;
        }

        this.bulletSpawn = this.worldItem.transform.Find("bullet_spawn");
        if (this.bulletSpawn == null)
            throw new System.Exception("Weapons bullet_spawn is null");

        if (this.AmmoCount != -1 && this.magazine != null)
        {
            this.magazine = new(this.magazine.MaxAmmo, this.AmmoCount, this.magazine.AmmoType);
        }

        Debug.Log("[i] New weapon created");
    }

    public void Shoot(Vector3 startPosition, Vector3 direction)
    {
        if (!this.worldItem.IsEquipped) return;
        if (!this.ReadyToShot) return;

        if (!this.magazine.TryTakeBullet(out Bullet bulletType))
        {
            Debug.Log("Trying to shoot with no ammo left");
            return;
        }

        bulletType.Shoot(startPosition, direction, this.hitLayers, shootSound: this.weaponScriptable.shootSound);
        this.lastShoot = Time.time;

        Object.Instantiate(this.Flash, this.bulletSpawn.position, this.worldItem.transform.rotation);
        Debug.Log("[i] Bullet shot from gun");
    }

    public void Shoot(Vector3 position, Vector3 direction, float spread)
    {
        if (!this.worldItem.IsEquipped) return;
        if (!this.ReadyToShot) return;

        // Gemini start how can i add spread to a gun
        Quaternion perfectAim = Quaternion.LookRotation(direction);
        float randomX = Random.Range(-spread, spread);
        float randomY = Random.Range(-spread, spread);

        Quaternion spreadRotation = Quaternion.Euler(randomX, randomY, 0);
        direction = perfectAim * spreadRotation * Vector3.forward;
        // Gemini end

        this.Shoot(position, direction);
    }

    public void Reload(int ammoCount, Bullet bulletType)
    {
        this.magazine.Refill(ammoCount, bulletType);
    }

    public void EquipAttachment(Attachment attachment)
    {
        if (this.equippedAttachments.ContainsKey(attachment.attachmentType))
        {
            Debug.Log("[i] Swapping attachment of type: " + attachment.attachmentType);
            // TODO: Add Swapping logic
            return;
        }

        this.equippedAttachments[attachment.attachmentType] = attachment;
        Debug.Log("[i] Equipped: " + attachment.ItemName);
    }

    public Attachment UnequipAttachment(AttachmentType type)
    {
        if (this.equippedAttachments.TryGetValue(type, out Attachment attachment))
        {
            this.equippedAttachments.Remove(type);
            Debug.Log($"[i] Unequipped: {attachment.ItemName} from {type} slot");
            return attachment;
        }

        Debug.LogWarning($"[w] Tried to unequip {type}, but nothing was there.");
        return null;
    }
}
