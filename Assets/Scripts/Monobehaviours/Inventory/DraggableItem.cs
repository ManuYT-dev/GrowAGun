using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

// https://www.youtube.com/watch?v=kWRyZ3hb1Vc
public class DraggableItem : BaseBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler
{
    public Image image;
    [HideInInspector] public Transform parentAfterDrag;

    [HideInInspector] public DropItem sourceSlot { get; set; }
    [HideInInspector] public AttachmentSlot sourceAttachmentSlot;

    public Item itemReference;

    public void OnBeginDrag(PointerEventData eventData)
    {
        Debug.Log("[i] Draging inventory item");
        this.parentAfterDrag = this.transform.parent;

        this.sourceSlot = this.GetComponentInParent<DropItem>();
        this.sourceAttachmentSlot = this.GetComponentInParent<AttachmentSlot>();

        if (this.sourceSlot == null)
        {
            Debug.Log("Sigma Ligma Igma Nigma GOon");
            int t = 1;
        }

        Transform canvasTransform = this.GetComponentInParent<Canvas>().rootCanvas.transform;
        this.transform.SetParent(canvasTransform);
        this.transform.SetAsLastSibling();
        this.image.raycastTarget = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        this.transform.position = Input.mousePosition;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        Debug.Log("[i] Stoped draging inventory item");
        this.transform.SetParent(this.parentAfterDrag);
        this.image.raycastTarget = true;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            if (this.itemReference == null)
                return;

            // Change current index to clicked slot if it is in hotbar ignore otherwise
            DropItem currentSlot = this.GetComponentInParent<DropItem>();
            if (this.itemReference.ItemInventory != null && currentSlot != null && currentSlot.isHotbar)
                this.itemReference.ItemInventory.currentIDX =  currentSlot.slotIndex;

            if (this.itemReference is Weapon weaponData)
            {
                Debug.Log("[i] Clicked on a weapon!");
                WeaponInfoPanel.Instance.DisplayInfo(weaponData);
            }
        }
    }
}
