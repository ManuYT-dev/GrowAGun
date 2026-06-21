using UnityEngine;
using UnityEngine.EventSystems;

public class AttachmentSlot: MonoBehaviour, IDropHandler
{
    [Header("Slot Settings")]
    public AttachmentType acceptedType;

    public void OnDrop(PointerEventData eventData)
    {
        GameObject dropped = eventData.pointerDrag;
        DraggableItem draggingItem = dropped.GetComponent<DraggableItem>();

        if (draggingItem == null || draggingItem.itemReference == null)
        {
            Debug.LogWarning("[w] The dragging item is either empty or has no ItemData");
            return;
        }

        if (draggingItem.itemReference is not Attachment attachment || attachment.attachmentType != acceptedType)
        {
            Debug.Log("[i] The current item is not allowed in the slot");
            return;
        }

        Weapon currentWeapon = WeaponInfoPanel.Instance.currentWeapon;

        if (currentWeapon == null)
        {
            Debug.LogWarning("[w] There is currently no weapon selected can´t move item into slot");
            return;
        }

        if (attachment is Magazine magazine && magazine.AllowedBulletType != currentWeapon.AllowedAmmoType)
        {
            Debug.Log("[i] Trying to equip a magazine that doesn´t fit");
            return;
        }

        // Gemini start: Add the swapping logic 
        Attachment oldAttachment = currentWeapon.EquipAttachment(attachment);

        if (oldAttachment != null)
        {
            DraggableItem oldUiItem = this.transform.GetComponentInChildren<DraggableItem>();

            if (oldUiItem != null && draggingItem.sourceSlot != null)
            {
                oldUiItem.parentAfterDrag = draggingItem.sourceSlot.transform;
                oldUiItem.transform.SetParent(draggingItem.sourceSlot.transform);

                if (draggingItem.sourceSlot.inventoryBackend != null)
                {
                    draggingItem.sourceSlot.inventoryBackend.TryAddItemAt(
                        oldAttachment,
                        draggingItem.sourceSlot.isHotbar,
                        draggingItem.sourceSlot.slotIndex
                    );
                }
            }
        }
        else
        {
            if (draggingItem.sourceSlot != null && draggingItem.sourceSlot.inventoryBackend != null)
            {
                draggingItem.sourceSlot.inventoryBackend.RemoveItemFromSlot(
                    draggingItem.sourceSlot.isHotbar,
                    draggingItem.sourceSlot.slotIndex,
                    hideItem: false
                );
            }
        }

        draggingItem.parentAfterDrag = this.transform;
        Debug.Log("[i] Equipped a new item");
        // Gemini end
    }
}
