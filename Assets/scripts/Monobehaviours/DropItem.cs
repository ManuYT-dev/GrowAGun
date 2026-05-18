using UnityEngine;
using UnityEngine.EventSystems;

// https://www.youtube.com/watch?v=kWRyZ3hb1Vc
public class DropItem : MonoBehaviour, IDropHandler
{
    public void OnDrop(PointerEventData eventData)
    {
        GameObject dropped = eventData.pointerDrag;
        DraggableItem draggingItem = dropped.GetComponent<DraggableItem>();
        if (transform.childCount == 0)
        {
            draggingItem.parentAfterDrag = transform;
            return;
        }
        else
        {
            DraggableItem transformsItem = transform.GetComponentInChildren<DraggableItem>();
            (transformsItem.transform.parent, draggingItem.parentAfterDrag) = (draggingItem.parentAfterDrag, transform);
        }
    }
}
