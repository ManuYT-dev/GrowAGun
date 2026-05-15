using UnityEngine;
using UnityEngine.UI;

public class ItemInteractor : MonoBehaviour
{
    public float interactRange;
    public LayerMask interactableLayer;

    private Entity currentEntity;
    private WorldItem _currentItem;
    public WorldItem currentItem
    {
        get { return _currentItem; }
        set
        {
            if (_currentItem == value) return;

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
    }

    void Update()
    {
        this.LookForItems();
    }

    private void LookForItems()
    {
        Ray ray = new(GlobalVariables.CurrentCamera.transform.position, GlobalVariables.CurrentCamera.transform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, this.interactRange * 100000, this.interactableLayer))
        {
            Debug.LogWarning("Found item");
            WorldItem hitItem = hit.collider.GetComponent<WorldItem>();
            this.currentItem = hitItem;
        }
        else
        {
            this.currentItem = null;
        }
    }
}
