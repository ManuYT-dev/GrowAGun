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
            // Add if (this.ItemScriptable is AttachmentScriptable) do something
            DraggableItem transformsItem = transform.GetComponentInChildren<DraggableItem>();
            (transformsItem.transform.parent, draggingItem.parentAfterDrag) = (draggingItem.parentAfterDrag, transform);
        }

        if (this.inventoryBackend != null && draggingItem.sourceSlot != null)
        {
            this.inventoryBackend.MoveOrSwapItem(draggingItem.sourceSlot, this);
        }
        Debug.Log("[i] Inventory item slot changed");
    }
}
