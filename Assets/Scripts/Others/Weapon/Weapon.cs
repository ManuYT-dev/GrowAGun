using Newtonsoft.Json;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;


[System.Serializable]
public class Weapon : Item
{
    [Header("Weapon Settings")]
    [JsonIgnore] [SerializeField] public LayerMask hitLayers = Physics.AllLayers; // Gemini Start: Wie kann ich nach bestimmten hitLayern filtern
    [JsonIgnore] [SerializeField] protected float shootInterval;
    [JsonIgnore][SerializeField] private Dictionary<AttachmentType, Attachment> _equipedAttachments = new();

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

            if (this.EquipedAttachments.TryGetValue(AttachmentType.Muzzle, out Attachment muzzle))
            {
                finalInterval *= muzzle.shootIntervalMultiplier;
            }

            return finalInterval;
        }
    }

    [JsonIgnore] public Dictionary<AttachmentType, Attachment> EquipedAttachments
    {
        get => this._equipedAttachments;
        private set => _equipedAttachments = value;
    }

    [JsonIgnore] public bool fullAuto { get; private set; }
    [JsonIgnore] public bool ReadyToShot => this.lastShoot + this.effectiveShootInterval <= Time.time;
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
            this.worldItem.EventEquip += _ =>
            {
                this.playerHandsContainer = _;

                foreach (KeyValuePair<AttachmentType, Attachment> keyValuePairs in this.EquipedAttachments)
                {
                    try
                    {
                        if (keyValuePairs.Value == null || keyValuePairs.Value.worldItem == null)
                            continue;
                        keyValuePairs.Value.worldItem.gameObject.SetActive(true);
                    }
                    catch
                    {
                        Debug.LogError("[e] Error while trying to activate a attachment");
                    }
                }
            };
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

        if (this.EquipedAttachments.TryGetValue(AttachmentType.Muzzle, out Attachment muzzle))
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

        if (this.EquipedAttachments.ContainsKey(attachment.attachmentType))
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

        this.EquipedAttachments[attachment.attachmentType] = attachment;
        Debug.Log("[i] Equipped: " + attachment.ItemName);

        return oldAttachment;
    }

    public Attachment UnequipAttachment(AttachmentType type)
    {
        if (this.EquipedAttachments.TryGetValue(type, out Attachment attachment))
        {
            this.EquipedAttachments.Remove(type);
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
        UIMananger.ShowCrosshair(false);

        if (this.hipFireLocalPosition == Vector3.zero && this.playerHandsContainer != null)
        {
            this.hipFireLocalPosition = this.playerHandsContainer.localPosition;
        }

        if (this.EquipedAttachments == null)
            return;
        if (!this.EquipedAttachments.TryGetValue(AttachmentType.Sight, out Attachment sight))
            return;

        sight.SetActiveCamera(true);
    }
    
    public void ZoomOut()
    {
        this.isAiming = false;
        UIMananger.ShowCrosshair(true);

        if (this.EquipedAttachments == null)
            return;
        if (!this.EquipedAttachments.TryGetValue(AttachmentType.Sight, out Attachment sight))
            return;

        sight.SetActiveCamera(false);
    }

    protected override void OnUpdate()
    {
        this.UpdateAimPosition();
    }

    // Gemini start: How can i make the gun scope in with a nice effect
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
            Vector3 activeAimPointWorld = this.scopeLocation.position;

            if (this.EquipedAttachments != null && this.EquipedAttachments.TryGetValue(AttachmentType.Sight, out Attachment sight))
            {
                MeshRenderer[] allRenderers = sight.worldItem.transform.GetComponentsInChildren<MeshRenderer>(true);

                foreach (MeshRenderer renderer in allRenderers)
                {
                    string objName = renderer.gameObject.name.ToLower();

                    if (objName.Contains("lens") || objName.Contains("glass") || objName.Contains("reticle"))
                    {
                        activeAimPointWorld = renderer.bounds.center;
                        break;
                    }
                }
            }

            Vector3 targetScopeWorldPos = cameraTransform.TransformPoint(new Vector3(0, 0, this.aimDistanceZ));
            Vector3 worldOffset = targetScopeWorldPos - activeAimPointWorld;
            Vector3 targetHandsWorldPos = this.playerHandsContainer.position + worldOffset;

            targetLocalPosition = cameraTransform.InverseTransformPoint(targetHandsWorldPos);
        }

        // Lerp is goated it is fast at first but gets slower overtime the 3 value is a percantage
        // value 1 = (0, 0, 0) value 2 = (8, 8, 8) value3 = 0.5 (50%) solution =  (4, 4, 4)
        this.playerHandsContainer.localPosition = Vector3.Lerp(
            this.playerHandsContainer.localPosition,
            targetLocalPosition,
            Time.deltaTime * this.aimSpeed
        );
    }
    // Gemini end
}
