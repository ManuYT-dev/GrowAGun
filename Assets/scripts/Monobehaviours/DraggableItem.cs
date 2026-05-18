using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

// https://www.youtube.com/watch?v=kWRyZ3hb1Vc
public class DraggableItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public Image image;
    [HideInInspector] public Transform parentAfterDrag;
    
    public void OnBeginDrag(PointerEventData eventData)
    {
        this.parentAfterDrag = transform.parent;
        Transform canvasTransform = GetComponentInParent<Canvas>().rootCanvas.transform;
        transform.SetParent(canvasTransform);
        transform.SetAsLastSibling();
        image.raycastTarget = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        transform.position = Input.mousePosition;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        transform.SetParent(this.parentAfterDrag);
        image.raycastTarget = true;
    }
}
