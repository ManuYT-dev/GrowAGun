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

        if (this.transform.childCount == 0)
        {
            currentWeapon.EquipAttachment(attachment);
            draggingItem.parentAfterDrag = this.transform;

            if (draggingItem.sourceSlot != null && draggingItem.sourceSlot.inventoryBackend != null)
            {
                draggingItem.sourceSlot.inventoryBackend.RemoveItemFromSlot(
                    draggingItem.sourceSlot.isHotbar,
                    draggingItem.sourceSlot.slotIndex
                    );
            }

            Debug.Log("[i] Equiped a new item");
        }
    }
}
