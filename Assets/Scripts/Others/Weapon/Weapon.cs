using Newtonsoft.Json;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Weapon : Item
{
    #region Inspector Set Parameters
    [Header("Weapon Settings")]
    [JsonIgnore] [SerializeField] public LayerMask hitLayers = Physics.AllLayers; // Gemini Start: Wie kann ich nach bestimmten hitLayern filtern
    [JsonIgnore] [SerializeField] private float shootInterval;

    [JsonIgnore] [SerializeField] private BulletScriptable _chamber;
    [JsonIgnore] [SerializeReference] private Transform muzzleLocation;
    [JsonIgnore] [SerializeReference] private Transform scopeLocation;
    [JsonIgnore] [SerializeReference] private Transform IronSightLocation;
    [JsonIgnore] [SerializeReference] private Dictionary<AttachmentType, Attachment> _equipedAttachments = new();

    [JsonProperty] private BulletID _chamberBulletID = BulletID.Null;
    #endregion

    #region Properties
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

    [JsonIgnore] public BulletScriptable chamber
    {
        get => this._chamber;
        set
        {
            this._chamber = value;
            this._chamberBulletID = value != null ? value.bulletID : BulletID.Null;
        }
    }

    [JsonIgnore] public int currentAmmoCount
    {
        get
        {
            int chamberLoaded = this.chamber != null ? 1 : 0;

            if (this.magazine == null)
                return chamberLoaded;

            return this.magazine.AmmoLeft + chamberLoaded;
        }
    }

    [JsonIgnore] public float aimDistanceZ => this.EquipedAttachments.ContainsKey(AttachmentType.Sight) ? this.EquipedAttachments[AttachmentType.Sight].aimDistanceZ : this.weaponScriptable.defaultIronSightDistanceZ;
    [JsonIgnore] public float scopeFOV => this.EquipedAttachments.ContainsKey(AttachmentType.Sight) ? this.EquipedAttachments[AttachmentType.Sight].scopeFOV : this.weaponScriptable.defaultIronSightFOV;
    [JsonIgnore] public bool fullAuto => this.weaponScriptable.fullAuto;
    [JsonIgnore] public bool ReadyToShot => this.lastShoot + this.effectiveShootInterval <= Time.time;
    [JsonIgnore] public bool HeldByPlayer => this.worldItem != null && this.worldItem.ItemOwner is Player player && player.CurrentItem?.ItemData == this;
    [JsonIgnore] public int MaxAmmo => (this.magazine?.MaxAmmo ?? 0) + 1; // +1 for the chamber
    [JsonIgnore] public bool isAiming { get; private set; }
    [JsonIgnore] public BulletType AllowedAmmoType => this.weaponScriptable.bulletType;

    [JsonProperty]
    public Dictionary<AttachmentType, Attachment> EquipedAttachments
    {
        get => this._equipedAttachments;
        private set => this._equipedAttachments = value;
    }
    #endregion

    #region Runtime vars
    [JsonIgnore] private bool hasSavedHipPosition = false;
    [JsonIgnore] private float lastShoot = float.MinValue;
    [JsonIgnore] private float defaultFOV = PlayerPrefs.GetFloat(Enum_PlayerPrefs.PlayerFOV.ToString(), 90);
    [JsonIgnore] private float lastSoundPlayed = 0;

    [JsonIgnore] private Vector3 hipFireLocalPosition = Vector3.zero;

    [JsonIgnore] private Transform playerHandsContainer;
    [JsonIgnore] private Object Flash;
    [JsonIgnore] private WeaponScriptable weaponScriptable;
    [JsonIgnore] [SerializeReference] private Magazine magazine;
    [JsonIgnore] private MeshRenderer cachedScopeGlass;
    #endregion

    #region Class Construction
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
            this.shootInterval              = this.weaponScriptable.shootInterval;
            this.Flash                      = this.weaponScriptable.Flash;
}
        else
        {
            Debug.LogWarning("[w] WeaponScriptable is null");
        }

        #region Get transforms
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

        if (this.IronSightLocation == null)
        {
            this.IronSightLocation = this.worldItem.transform.Find("IronSightLocation");

            if (this.IronSightLocation == null)
                this.IronSightLocation = this.scopeLocation;
        }
        #endregion

        if (this.chamber == null && this._chamberBulletID != BulletID.Null)
        {
            this.chamber = IDToBullet.GetBulletByID(this._chamberBulletID);
        }

        this.InitializeEvents();
        Debug.Log("[i] New weapon created");
    }
    #endregion

    #region Overrides
    public override void Load(ItemScriptable baseData, WorldItem targetWorldItem = null)
    {
        base.Load(baseData, targetWorldItem);

        if (baseData is WeaponScriptable weaponData)
        {
            this.Setup(weaponData);

            if (this._chamberBulletID != BulletID.Null)
            {
                this.chamber = IDToBullet.GetBulletByID(this._chamberBulletID);
            }

            // Clear attachments because we create them new with worldItem and add them to the gun
            List<Attachment> tempDict = new(this.EquipedAttachments.Values);
            this.EquipedAttachments.Clear();

            foreach (Attachment attachment in tempDict)
            {
                ItemScriptable itemScriptable = IDToScriptable.GetObject(attachment.ScriptableID);
                attachment.Load(itemScriptable);

                if (attachment.worldItem != null)
                {
                    this.EquipAttachment(attachment);
                }
            }

            Debug.Log($"[i] Weapon '{this.ItemName}' specific data successfully re-linked from save.");
        }
        else
        {
            Debug.LogError("[E] Tried to load a Weapon, but the provided ItemScriptable is not a WeaponScriptable!");
        }
    }

    protected override void OnUpdate()
    {
        if (this.HeldByPlayer)
        {
            this.UpdateAimPosition();
        }
    }
    #endregion

    #region General Weapon Functions
    public void PlayMagEmptySound()
    {
        if (this.chamber == null && (this.lastSoundPlayed + this.effectiveShootInterval <= Time.time))
        {
            if (this.weaponScriptable.emptyMagazineReload != null)
            {
                AudioManager.instance?.PlaySound(this.weaponScriptable.emptyMagazineReload);
            }

            this.lastSoundPlayed = Time.time;
            return;
        }
    }

    public void Shoot(Vector3 eyeOrigin, Vector3 endPosition)
    {
        if (!this.worldItem.IsEquipped)
            return;

        if (!this.ReadyToShot)
            return;

        if (this.GunInWall(eyeOrigin))
            return;

        this.LoadChamber();
        this.PlayMagEmptySound();

        if (this.chamber == null)
            return;

        this.EquipedAttachments.TryGetValue(AttachmentType.Muzzle, out Attachment Muzzle);

        Vector3 startPosition = this.muzzleLocation.position;
        Vector3 direction = (endPosition - startPosition).normalized;

        this.chamber.Shoot(startPosition, direction, this.hitLayers, Muzzle: Muzzle);
        this.lastShoot = Time.time;

        this.chamber = null;
        this.LoadChamber();

        if (this.HeldByPlayer)
            UIManager.Instance.UIweaponManager.UpdateTextDesigns(this);

        Object.Instantiate(this.Flash, startPosition, Quaternion.LookRotation(direction));
        Debug.Log("[i] Bullet shot from gun");
    }

    public void Shoot(Vector3 eyeOrigin, Vector3 endPosition, float spread)
    {
        // Gemini start: How can i update the shoot function to now start at the muzzle and have a end position
        Vector3 directionToTarget = endPosition - this.muzzleLocation.position;
        float originalDistance = directionToTarget.magnitude;

        Quaternion perfectAim = Quaternion.LookRotation(directionToTarget.normalized);
        
        float randomX = Random.Range(-spread, spread);
        float randomY = Random.Range(-spread, spread);
        Quaternion spreadRotation = Quaternion.Euler(randomX, randomY, 0);

        Vector3 spreadDirection = perfectAim * spreadRotation * Vector3.forward;
        Vector3 newEndPosition = this.muzzleLocation.position + (spreadDirection * originalDistance);
        // Gemini end

        this.Shoot(eyeOrigin, newEndPosition);
    }

    public int Reload(int availableAmmo, BulletScriptable bulletType)
    {
        if (availableAmmo <= 0)
            return 0;

        if (bulletType.bulletType != this.weaponScriptable.bulletType)
        {
            Debug.LogWarning("[w] Trying to reload the wrong ammo type");
            return availableAmmo;
        }

        int ammoToGiveBack = availableAmmo;

        if (this.chamber == null && ammoToGiveBack > 0)
        {
            this.chamber = bulletType;
            ammoToGiveBack--;
        }

        if (this.magazine != null && ammoToGiveBack > 0)
        {
            ammoToGiveBack = this.magazine.Refill(ammoToGiveBack, bulletType);
        }

        if (this.HeldByPlayer)
            UIManager.Instance.UIweaponManager.UpdateTextDesigns(this);

        return ammoToGiveBack;
    }

    public void LoadChamber()
    {
        if (this.chamber == null)
        {
            if (this.magazine == null || !this.magazine.TryTakeBullet(out BulletScriptable _scriptable))
            {
                Debug.LogWarning("Trying to load with no ammo left");
                return;
            }
            this.chamber = _scriptable;
        }
    }

    private bool GunInWall(Vector3 eyeOrigin)
    {
        Vector3 actualStartPoint = this.muzzleLocation.position;
        Vector3 eyeToMuzzle = this.muzzleLocation.position - eyeOrigin;

        Ray ray = new(eyeOrigin, eyeToMuzzle.normalized);

        int HolderLayerID = this.worldItem.transform.root.gameObject.layer; // Get the layer of the entity holding the item
        int WeaponLayerID = this.worldItem.gameObject.layer; // Get the layer of the weapon
        // Layermask uses 4 Byte (32 Bits == 32 Layers Total) thats why we need shifting (<<) which we learned in cabs
        // And we need ~ to negate so we take AllLayers except these 2 (~ swaps 0 to 1 and 1 to 0)
        LayerMask maskWithoutPlayer = ~((1 << HolderLayerID) | (1 << WeaponLayerID)); // Raycast of all Layers except the layer of the one holding the item

        if (Physics.Raycast(ray, out RaycastHit wallHit, eyeToMuzzle.magnitude, maskWithoutPlayer))
            return true;
        return false;
    }
    #endregion

    #region Attachments
    public Attachment EquipAttachment(Attachment attachment)
    {
        Attachment oldAttachment = null;

        if (attachment.worldItem == null)
        {
            Debug.LogError("[e] Attachment has no WorldItem");
            return null;
        }

        if (this.EquipedAttachments.ContainsKey(attachment.attachmentType))
        {
            Debug.Log("[i] Swapping attachment of type: " + attachment.attachmentType);
            oldAttachment = this.UnequipAttachment(attachment.attachmentType);
        }

        this.EquipedAttachments[attachment.attachmentType] = attachment;
        bool shouldBeVisible = true;

        switch (attachment.attachmentType)
        {
            case AttachmentType.Sight:
                attachment.worldItem.transform.SetParent(this.scopeLocation);
                this.FindAndCacheScopeGlass();
                break;

            case AttachmentType.Muzzle:
                attachment.worldItem.transform.SetParent(this.muzzleLocation);
                break;

            case AttachmentType.Magazine:
                this.magazine = attachment.worldItem.ItemData is Magazine mag ? mag : null;

                attachment.worldItem.transform.SetParent(this.worldItem.transform);
                shouldBeVisible = false;

                if (this.HeldByPlayer)
                    UIManager.Instance.UIweaponManager.UpdateTextDesigns(this);
                break;
        }

        attachment.worldItem.transform.localScale = Vector3.one; // Hardcoded because all attachments have default (1, 1, 1) scale

        if (this.HeldByPlayer && this.worldItem != null && this.worldItem.gameObject != null)
        {
            int currentWeaponLayer = this.worldItem.gameObject.layer;
            Entity.SetLayerRecursively(this.worldItem.gameObject, currentWeaponLayer);
        }


        if (attachment.worldItem.TryGetComponent(out Rigidbody rb)){
            rb.useGravity = false;

            rb.isKinematic = true;
            rb.constraints = RigidbodyConstraints.None;
        }

        attachment.worldItem.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
        attachment.worldItem.gameObject.SetActive(shouldBeVisible);
        attachment.worldItem.IsOnGround = false;

        attachment.IsEquiped = true;
        this.UpdateAttachmentPanel();

        Debug.Log("[i] Equipped: " + attachment.ItemName);

        return oldAttachment;
    }

    public Attachment UnequipAttachment(AttachmentType type)
    {
        switch (type)
        {
            case AttachmentType.Magazine:
                this.magazine = null;
                break;

            case AttachmentType.Sight:
                this.cachedScopeGlass = null;
                break;
        }

        if (this.EquipedAttachments.TryGetValue(type, out Attachment attachment))
        {
            this.EquipedAttachments.Remove(type);

            attachment.worldItem.transform.SetParent(null);
            attachment.worldItem.transform.localScale = Vector3.one;
            attachment.IsEquiped = false;
            attachment.worldItem.gameObject.SetActive(true);

            if (attachment.worldItem.TryGetComponent(out Rigidbody rb))
            {
                rb.useGravity = true;

                rb.isKinematic = false;
                rb.constraints = RigidbodyConstraints.None;
            }

            this.UpdateAttachmentPanel();

            Debug.Log($"[i] Unequipped: {attachment.ItemName} from {type} slot");
            return attachment;
        }

        Debug.LogWarning($"[w] Tried to unequip {type}, but nothing was there.");
        return null;
    }

    private void UpdateAttachmentPanel()
    {
        if (WeaponInfoPanel.Instance == null || WeaponInfoPanel.Instance.currentWeapon != this)
        {
            Debug.Log("[i] Current weapon isnt the InfoPanel weapon. Returning");
            return;
        }

        WeaponInfoPanel.Instance.DisplayInfo(this);
    }
    #endregion

    #region Zooming
    public void ZoomIn()
    {
        if (!this.HeldByPlayer)
            return;

        if (GlobalVariables.Instance != null)
            GlobalVariables.Instance.scoopingGun = true;

        this.isAiming = true;
        UIManager.ShowCrosshair(false);

        if (this.hipFireLocalPosition == Vector3.zero && this.playerHandsContainer != null)
        {
            this.hipFireLocalPosition = this.playerHandsContainer.localPosition;
        }

        this.defaultFOV = PlayerPrefs.GetFloat(Enum_PlayerPrefs.PlayerFOV.ToString(), 90f);

        if (this.EquipedAttachments == null)
            return;

        if (!this.EquipedAttachments.TryGetValue(AttachmentType.Sight, out Attachment sight))
            return;

        sight.SetActiveCamera(true);
    }

    public void ZoomOut()
    {
        if (!this.HeldByPlayer)
            return;

        if (GlobalVariables.Instance != null)
            GlobalVariables.Instance.scoopingGun = false;

        this.isAiming = false;
        UIManager.ShowCrosshair(true);

        if (this.EquipedAttachments == null)
            return;

        if (this.EquipedAttachments.TryGetValue(AttachmentType.Sight, out Attachment sight))
            sight.SetActiveCamera(false);
    }

    // Gemini start: How can i make the gun scope in with a nice effect
    public void UpdateAimPosition()
    {
        if (this.worldItem == null || !this.worldItem.IsEquipped || this.playerHandsContainer == null)
            return;

        Transform cameraTransform = this.playerHandsContainer.parent;
        if (cameraTransform == null)
            return;

        if (!this.hasSavedHipPosition)
        {
            this.hipFireLocalPosition = this.playerHandsContainer.localPosition;
            this.hasSavedHipPosition = true;
        }

        Vector3 targetLocalPosition = this.hipFireLocalPosition;
        float targetFOV = this.defaultFOV;

        if (this.isAiming)
        {
            Vector3 activeAimPointWorld = this.scopeLocation.position;

            activeAimPointWorld = this.cachedScopeGlass != null ? 
                    this.cachedScopeGlass.bounds.center : this.IronSightLocation.position;

            Vector3 targetScopeWorldPos = cameraTransform.TransformPoint(new Vector3(0, 0, this.aimDistanceZ));
            Vector3 worldOffset = targetScopeWorldPos - activeAimPointWorld;
            Vector3 targetHandsWorldPos = this.playerHandsContainer.position + worldOffset;

            targetLocalPosition = cameraTransform.InverseTransformPoint(targetHandsWorldPos);
            targetFOV = this.scopeFOV;
        }

        // Lerp is goated it is fast at first but gets slower overtime the 3 value is a percantage
        // value 1 = (0, 0, 0) value 2 = (8, 8, 8) value3 = 0.5 (50%) solution =  (4, 4, 4)
        this.playerHandsContainer.localPosition = Vector3.Lerp(
            this.playerHandsContainer.localPosition,
            targetLocalPosition,
            Time.deltaTime / (this.weaponScriptable.aimDuration * 0.1f)
        );

        float Value = Mathf.Lerp(
            GlobalVariables.Instance.CurrentCamera.fieldOfView,
            targetFOV,
            Time.deltaTime / (this.weaponScriptable.aimDuration * 0.1f)
        );
        
        GlobalVariables.Instance.CurrentCamera.fieldOfView = Value;
        GlobalVariables.Instance.ItemCamera.fieldOfView = Value;
        // Gemini end
    }
    #endregion

    #region Privates
    private void InitializeEvents()
    {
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

                if (this.HeldByPlayer)
                {
                    UIManager.Instance.UIweaponManager.UpdateTextDesigns(this);
                    UIManager.Instance.UIweaponManager.SetUIVisibility(true);
                }
            };

            this.worldItem.EventUnEquip += () => Cancel(true);
            this.worldItem.EventDrop += () => Cancel(true);
        }
    }

    private void Cancel(bool hideUI = false)
    {
        if (!this.HeldByPlayer)
            return;

        this.ZoomOut();

        if (this.hasSavedHipPosition && this.playerHandsContainer != null)
            this.playerHandsContainer.localPosition = this.hipFireLocalPosition;

        if (GlobalVariables.Instance != null && GlobalVariables.Instance.CurrentCamera != null)
        {
            GlobalVariables.Instance.CurrentCamera.fieldOfView = this.defaultFOV;
            GlobalVariables.Instance.ItemCamera.fieldOfView = this.defaultFOV;
        }

        if (hideUI && UIManager.Instance != null)
            UIManager.Instance.UIweaponManager?.SetUIVisibility(false);

        this.playerHandsContainer = null;
    }

    // Gemini: Get the lens
    private void FindAndCacheScopeGlass()
    {
        this.cachedScopeGlass = null;

        if (this.EquipedAttachments != null && this.EquipedAttachments.TryGetValue(AttachmentType.Sight, out Attachment sight))
        {
            MeshRenderer[] allRenderers = sight.worldItem.transform.GetComponentsInChildren<MeshRenderer>(true);

            foreach (MeshRenderer renderer in allRenderers)
            {
                string objName = renderer.gameObject.name.ToLower();

                if (objName.Contains("lens") || objName.Contains("glass") || objName.Contains("reticle"))
                {
                    this.cachedScopeGlass = renderer;
                    break;
                }
            }
        }
    }
    // Gemini end
    #endregion
}
