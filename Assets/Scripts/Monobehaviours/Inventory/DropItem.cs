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
            draggingItem.parentAfterDrag = transform;
        }
        else
        {
            DraggableItem transformsItem = transform.GetComponentInChildren<DraggableItem>();

            if (transformsItem == null)
                return;

            if (transformsItem.itemReference is Weapon weapon && draggingItem.itemReference is Attachment attachment)
            {
                weapon.EquipAttachment(attachment);
                Destroy(draggingItem.gameObject);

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
