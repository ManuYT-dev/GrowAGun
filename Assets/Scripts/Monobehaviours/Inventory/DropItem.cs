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
                        bool success = this.inventoryBackend.TryAddItemAt(attachment, this.isHotbar, this.slotIndex);

                        if (success)
                        {
                            currentWeapon.UnequipAttachment(draggingItem.sourceAttachmentSlot.acceptedType);
                            Destroy(draggingItem.gameObject);
                            Debug.Log("[i] Moved attachment from weapon back to inventory");
                        }
                    }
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
                if (attachment is Magazine magazine && magazine.AllowedBulletType != weapon.AllowedAmmoType)
                {
                    Debug.Log("[i] Trying to equip a magazine that doesn´t fit");
                    return;
                }

                // if the item comes from the hotbar
                if (draggingItem.sourceSlot != null)
                {
                    // Equip the new attachment and if a attachment was on the slot then we get it returned
                    Attachment oldAttachment = weapon.EquipAttachment(attachment);

                    if (oldAttachment != null)
                    {
                        if (draggingItem.sourceSlot.inventoryBackend != null)
                        {
                            // Clear the slot
                            draggingItem.sourceSlot.inventoryBackend.RemoveItemFromSlot(
                                draggingItem.sourceSlot.isHotbar,
                                draggingItem.sourceSlot.slotIndex,
                                hideItem: false
                            );

                            // Put old weapon attachment in slot
                            draggingItem.sourceSlot.inventoryBackend.TryAddItemAt(
                                oldAttachment,
                                draggingItem.sourceSlot.isHotbar,
                                draggingItem.sourceSlot.slotIndex
                            );
                        }
                    }
                    else
                    {
                        // We remove the item from the inventory because we put it on a gun
                        if (draggingItem.sourceSlot.inventoryBackend != null)
                        {
                            draggingItem.sourceSlot.inventoryBackend.RemoveItemFromSlot(
                                draggingItem.sourceSlot.isHotbar,
                                draggingItem.sourceSlot.slotIndex,
                                hideItem: false
                            );
                        }
                    }

                    // We destroy the ui object to not have duplicates
                    Destroy(draggingItem.gameObject);

                    if (WeaponInfoPanel.Instance != null && WeaponInfoPanel.Instance.currentWeapon == weapon)
                    {
                        WeaponInfoPanel.Instance.DisplayInfo(weapon);
                    }

                    Debug.Log("[i] Attachment equipped via inventory drop");
                    return;
                }

                // If the item comes from a attachment slot
                if (draggingItem.sourceAttachmentSlot != null)
                {
                    Weapon activeWeapon = WeaponInfoPanel.Instance.currentWeapon;

                    if (activeWeapon != null)
                    {
                        // Unequip the attachment from the UI (Selected gun)
                        activeWeapon.UnequipAttachment(draggingItem.sourceAttachmentSlot.acceptedType);

                        // Equip the Attachment on the new gun we are pulling the attachment on
                        Attachment oldAttachment = weapon.EquipAttachment(attachment);

                        if (oldAttachment != null)
                        {
                            // If we had a attachment on the gun we swap them
                            activeWeapon.EquipAttachment(oldAttachment);
                        }
                    }

                    Destroy(draggingItem.gameObject);

                    if (WeaponInfoPanel.Instance != null)
                    {
                        Weapon currentUIWeapon = WeaponInfoPanel.Instance.currentWeapon;

                        if (currentUIWeapon == weapon || currentUIWeapon == activeWeapon)
                            WeaponInfoPanel.Instance.DisplayInfo(WeaponInfoPanel.Instance.currentWeapon);
                    }

                    Debug.Log("[i] Attachment swapped between weapon slot and inventory weapon");
                    return;
                }
            }

            (transformsItem.transform.parent, draggingItem.parentAfterDrag) = (draggingItem.parentAfterDrag, this.transform);
        }

        if (this.inventoryBackend != null && draggingItem.sourceSlot != null)
        {
            this.inventoryBackend.MoveOrSwapItem(draggingItem.sourceSlot, this);
        }
        Debug.Log("[i] Inventory item slot changed");
        // Noch nie hab ich so viel kommentiert in einer File sei Froh Peter
    }
}