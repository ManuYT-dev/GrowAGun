using TMPro;
using UnityEngine;

public class WeaponInfoPanel : MonoBehaviour
{
    public static WeaponInfoPanel Instance { get; private set; }

    [Header("UI References")]
    public GameObject panelContainer;
    public TextMeshProUGUI weaponNameText;
    public TextMeshProUGUI ammoStatsText;

    public AttachmentSlot opticSlot;
    public AttachmentSlot muzzleSlot;
    public AttachmentSlot magazineSlot;

    [Header("Prefabs")]
    public GameObject draggableItemPrefab;
    [SerializeReference] public Weapon currentWeapon;

    private void Awake()
    {
        if (WeaponInfoPanel.Instance == null)
        {
            WeaponInfoPanel.Instance = this;
        }
        else
        {
            Destroy(this.gameObject);
        }

        this.panelContainer.SetActive(false);
    }

    public void DisplayInfo(Weapon weapon)
    {
        this.panelContainer.SetActive(true);

        this.weaponNameText.text = $"Weapon: {weapon.ItemName}";
        this.ammoStatsText.text = $"Ammo: {weapon.currentAmmoCount}/{weapon.MaxAmmo} {(weapon.chamber != null ? weapon.chamber.bulletID : weapon.AllowedAmmoType)}";
        this.currentWeapon = weapon;

        this.UpdateVisualSlots(weapon);
    }

    public void HideInfo()
    {
        this.panelContainer.SetActive(false);
    }

    private void UpdateVisualSlots(Weapon weapon)
    {
        this.ClearSlot(this.muzzleSlot.transform);
        this.ClearSlot(this.opticSlot.transform);
        this.ClearSlot(this.magazineSlot.transform);

        if (weapon.EquipedAttachments.TryGetValue(AttachmentType.Sight, out Attachment sightData))
        {
            this.SpawnAttachmentIcon(sightData, this.opticSlot.transform);
        }

        if (weapon.EquipedAttachments.TryGetValue(AttachmentType.Muzzle, out Attachment muzzleData))
        {
            this.SpawnAttachmentIcon(muzzleData, this.muzzleSlot.transform);
        }

        if (weapon.EquipedAttachments.TryGetValue(AttachmentType.Magazine, out Attachment magazineData))
        {
            this.SpawnAttachmentIcon(magazineData, this.magazineSlot.transform);
        }
    }

    private void ClearSlot(Transform slotTransform)
    {
        foreach (Transform child in slotTransform)
        {
            if (child.name.ToLower().Contains("text"))
                continue;

            Destroy(child.gameObject);
        }
    }

    private void SpawnAttachmentIcon(Attachment attachment, Transform parentSlot)
    {
        if (this.draggableItemPrefab == null)
        {
            Debug.LogWarning("[w] DraggableItem Prefab is not assigned in WeaponInfoPanel");
            return;
        }

        GameObject iconObj = Instantiate(this.draggableItemPrefab, parentSlot);

        iconObj.transform.localPosition = Vector3.zero;

        if (iconObj.TryGetComponent(out DraggableItem dragItem))
        {
            dragItem.image.sprite = attachment.ItemIcon;
            dragItem.itemReference = attachment;
        }
    }
}