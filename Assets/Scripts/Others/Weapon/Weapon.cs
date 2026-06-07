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
    [JsonIgnore] [SerializeReference] private Transform muzzleLocation;
    [JsonIgnore] [SerializeReference] private Transform scopeLocation;

    [Header("Aiming Settings")]
    [JsonIgnore] public float aimSpeed = 10f;
    [JsonIgnore] public float aimDistanceZ = 0.2f;

    [JsonIgnore] public bool isAiming { get; private set; }
    [JsonIgnore] private bool hasSavedHipPosition = false;
    [JsonIgnore] private Vector3 hipFireLocalPosition = Vector3.zero;
    [JsonIgnore] private Transform playerHandsContainer;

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

    [JsonIgnore] public float effectiveShootInterval
    {
        get
        {
            float finalInterval = this.shootInterval;

            if (this.equipedAttachments.TryGetValue(AttachmentType.Muzzle, out Attachment muzzle))
            {
                finalInterval *= muzzle.shootIntervalMultiplier;
            }

            return finalInterval;
        }
    }

    [JsonIgnore] public bool fullAuto { get; private set; }
    [JsonIgnore] public bool ReadyToShot => this.lastShoot + this.effectiveShootInterval <= Time.time;
    [JsonIgnore] public Dictionary<AttachmentType, Attachment> equipedAttachments { get; private set; } = new();

    [JsonIgnore] private float lastShoot = float.MinValue;
    [JsonIgnore] private Object Flash;
    [JsonIgnore] private WeaponScriptable weaponScriptable;

    protected Weapon(): base() { }

    public Weapon(WeaponScriptable itemScriptable): base(itemScriptable)
    {
        this.Setup(itemScriptable);
    }

    public Weapon(WeaponScriptable itemScriptable, WorldItem worldItem): base(itemScriptable, worldItem)
    {
        this.Setup(itemScriptable);
    }

    private void Setup(WeaponScriptable weaponScriptable)
    {
        this.weaponScriptable = weaponScriptable;

        if (this.weaponScriptable != null)
        {
            int startingAmmo = this.AmmoCount != -1 ? this.AmmoCount : this.weaponScriptable.MagazineBullets;
            this.magazine = new Magazine(this.weaponScriptable.MagazineCapacity, startingAmmo, this.weaponScriptable.bullet);

            this.fullAuto = this.weaponScriptable.fullAuto;
            this.shootInterval = this.weaponScriptable.shootInterval;
            this.magazine = this.weaponScriptable.magazine;
            this.Flash = this.weaponScriptable.Flash;
        }
        else
        {
            Debug.LogWarning("[w] WeaponScriptable is null");
        }

        if (this.muzzleLocation == null)
        {
            this.muzzleLocation = this.worldItem.transform.Find("MuzzleLocation");

            if (this.muzzleLocation == null)
                throw new System.Exception("Weapons MuzzleLocation is null");
        }

        if (this.scopeLocation == null)
        {
            this.scopeLocation = this.worldItem.transform.Find("ScopeLocation");

            if (this.scopeLocation == null)
                throw new System.Exception("Weapons ScopeLocation is null");
        }

        if (this.worldItem != null)
        {
            this.worldItem.EventEquip += _ => this.playerHandsContainer = _;
            this.worldItem.EventUnEquip += () => this.playerHandsContainer = null;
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

        if (this.equipedAttachments.TryGetValue(AttachmentType.Muzzle, out Attachment muzzle))
        {
            bulletType.Muzzle = muzzle;
        }
        else
        {
            bulletType.Muzzle = null;
        }

        bulletType.Shoot(startPosition, direction, this.hitLayers, shootSound: this.weaponScriptable.shootSound);
        this.lastShoot = Time.time;

        Object.Instantiate(this.Flash, this.muzzleLocation.position, this.worldItem.transform.rotation);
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

    public Attachment EquipAttachment(Attachment attachment)
    {
        Attachment oldAttachment = null;

        if (this.equipedAttachments.ContainsKey(attachment.attachmentType))
        {
            Debug.Log("[i] Swapping attachment of type: " + attachment.attachmentType);
            oldAttachment = this.UnequipAttachment(attachment.attachmentType);
        }

        switch (attachment.attachmentType)
        {
            case AttachmentType.Sight:
                attachment.worldItem.transform.SetParent(this.scopeLocation);
                break;

            case AttachmentType.Muzzle:
                attachment.worldItem.transform.SetParent(this.muzzleLocation);
                break;
        }

        attachment.worldItem.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
        attachment.worldItem.gameObject.SetActive(true);

        this.equipedAttachments[attachment.attachmentType] = attachment;
        Debug.Log("[i] Equipped: " + attachment.ItemName);

        return oldAttachment;
    }

    public Attachment UnequipAttachment(AttachmentType type)
    {
        if (this.equipedAttachments.TryGetValue(type, out Attachment attachment))
        {
            this.equipedAttachments.Remove(type);
            attachment.worldItem.transform.SetParent(null);

            Debug.Log($"[i] Unequipped: {attachment.ItemName} from {type} slot");
            return attachment;
        }

        Debug.LogWarning($"[w] Tried to unequip {type}, but nothing was there.");
        return null;
    }

    public void ZoomIn()
    {
        this.isAiming = true;

        if (this.hipFireLocalPosition == Vector3.zero && this.playerHandsContainer != null)
        {
            this.hipFireLocalPosition = this.playerHandsContainer.localPosition;
        }

        if (this.equipedAttachments == null)
            return;
        if (!this.equipedAttachments.TryGetValue(AttachmentType.Sight, out Attachment sight))
            return;

        sight.SetActiveCamera(true);
    }
    
    public void ZoomOut()
    {
        this.isAiming = false;

        if (this.equipedAttachments == null)
            return;
        if (!this.equipedAttachments.TryGetValue(AttachmentType.Sight, out Attachment sight))
            return;

        sight.SetActiveCamera(false);
    }

    protected override void OnUpdate()
    {
        this.UpdateAimPosition();
    }

    public void UpdateAimPosition()
    {
        if (this.worldItem == null || !this.worldItem.IsEquipped || this.playerHandsContainer == null) return;

        Transform cameraTransform = this.playerHandsContainer.parent;
        if (cameraTransform == null) return;

        if (!this.hasSavedHipPosition)
        {
            this.hipFireLocalPosition = this.playerHandsContainer.localPosition;
            this.hasSavedHipPosition = true;
        }

        Vector3 targetLocalPosition = this.hipFireLocalPosition;

        if (this.isAiming)
        {
            Transform activeAimPoint = this.scopeLocation;

            if (this.equipedAttachments != null && this.equipedAttachments.TryGetValue(AttachmentType.Sight, out Attachment sight))
            {
                Camera pipCamera = sight.worldItem.transform.GetComponentInChildren<Camera>(true);
                if (pipCamera != null)
                {
                    activeAimPoint = pipCamera.transform;
                }
            }

            if (activeAimPoint != null)
            {
                Vector3 targetScopeWorldPos = cameraTransform.TransformPoint(new Vector3(0, 0, this.aimDistanceZ));
                Vector3 worldOffset = targetScopeWorldPos - activeAimPoint.position;
                Vector3 targetHandsWorldPos = this.playerHandsContainer.position + worldOffset;
                targetLocalPosition = cameraTransform.InverseTransformPoint(targetHandsWorldPos);
            }
        }

        this.playerHandsContainer.localPosition = Vector3.Lerp(
            this.playerHandsContainer.localPosition,
            targetLocalPosition,
            Time.deltaTime * this.aimSpeed
        );
    }
}
