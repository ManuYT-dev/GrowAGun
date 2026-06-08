using UnityEngine;
using UnityEngine.EventSystems;

// https://www.youtube.com/watch?v=kWRyZ3hb1Vc
public class DropItem : BaseBehaviour, IDropHandler
{
    public int slotIndex;
    public bool isHotbar;

    [Header("References")]
    public Inventory inventoryBackend;

    public void OnDrop(PointerEventData eventData)
    {
        GameObject dropped = eventData.pointerDrag;
        DraggableItem draggingItem = dropped.GetComponent<DraggableItem>();

        if (draggingItem == null)
            return;

        if (this.transform.childCount == 0)
        {
            if (draggingItem.sourceAttachmentSlot != null) // If it was in a attachment slot before
            {
                Weapon currentWeapon = WeaponInfoPanel.Instance.currentWeapon;
                if (currentWeapon != null)
                {
                    Attachment attachment = currentWeapon.UnequipAttachment(draggingItem.sourceAttachmentSlot.acceptedType);

                    if (this.inventoryBackend != null)
                    {
                        this.inventoryBackend.TryAddItemAt(attachment, this.isHotbar, this.slotIndex);
                    }

                    Destroy(draggingItem.gameObject);
                    Debug.Log("[i] Moved attachment from weapon back to inventory");
                }
                return;
            }

            draggingItem.parentAfterDrag = this.transform;
        }

        else
        {
            DraggableItem transformsItem = this.transform.GetComponentInChildren<DraggableItem>();

            if (transformsItem == null)
                return;

            // When we pull a attachment on a weapon
            if (transformsItem.itemReference is Weapon weapon && draggingItem.itemReference is Attachment attachment)
            {
                Attachment oldAttachment = weapon.EquipAttachment(attachment); Destroy(draggingItem.gameObject);

                if (oldAttachment != null)
                {
                    if (draggingItem.sourceSlot != null && draggingItem.sourceSlot.inventoryBackend != null)
                    {
                        draggingItem.sourceSlot.inventoryBackend.TryAddItemAt(
                            oldAttachment,
                            draggingItem.sourceSlot.isHotbar,
                            draggingItem.sourceSlot.slotIndex
                        );
                    }
                }
                else
                {
                    if (draggingItem.sourceSlot != null && draggingItem.sourceSlot.inventoryBackend != null)
                    {
                        draggingItem.sourceSlot.inventoryBackend.RemoveItemFromSlot(
                            draggingItem.sourceSlot.isHotbar,
                            draggingItem.sourceSlot.slotIndex
                        );
                    }
                }

                if (WeaponInfoPanel.Instance != null && WeaponInfoPanel.Instance.currentWeapon == weapon)
                {
                    WeaponInfoPanel.Instance.DisplayInfo(weapon);
                }

                Debug.Log("[i] Attachment equipped via inventory drop");
                return;
            }

            (transformsItem.transform.parent, draggingItem.parentAfterDrag) = (draggingItem.parentAfterDrag, transform);
        }

        if (this.inventoryBackend != null && draggingItem.sourceSlot != null)
        {
            this.inventoryBackend.MoveOrSwapItem(draggingItem.sourceSlot, this);
        }
        Debug.Log("[i] Inventory item slot changed");
    }
}
