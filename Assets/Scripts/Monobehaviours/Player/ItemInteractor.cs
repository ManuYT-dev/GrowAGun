using UnityEngine;

public class ItemInteractor : BaseBehaviour
{
    public float interactRange;
    public LayerMask interactableLayer;

    private Entity currentEntity;
    private Interactable _currentItem;
    public Interactable CurrentItem
    {
        get {
            return _currentItem;
        }
        private set
        {
            if (_currentItem == value)
                return;

            if (_currentItem != null)
                _currentItem.HideText();

            _currentItem = value;

            if (_currentItem != null)
            {
                _currentItem.ShowText(this.currentEntity);
            }
        }
    }

    private void Start()
    {
        this.interactRange = 3f;
        this.interactableLayer = LayerMask.GetMask("Interactable");
        this.currentEntity = this.gameObject.GetComponent<Entity>();
        Debug.Log("[i] ItemInteractor started");
    }

    void Update()
    {
        this.LookForItems();
    }

    private void LookForItems()
    {
        Ray ray = new(GlobalVariables.Instance.CurrentCamera.transform.position, GlobalVariables.Instance.CurrentCamera.transform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, this.interactRange, this.interactableLayer))
        {
            //Debug.Log("Found item");
            Interactable hitItem = hit.collider.GetComponentInParent<Interactable>();
            this.CurrentItem = hitItem;
        }
        else
        {
            this.CurrentItem = null;
        }
    }
}
