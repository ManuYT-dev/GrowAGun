using UnityEngine;

public class Entity : BaseBehaviour
{
    [SerializeField] private float _health;
    public float Health
    {
        get { return _health; }
        set { _health = value; }
    }

    [SerializeField] private Transform itemSocket;
    public Transform Foot;
    [SerializeReference] private WorldItem _currentItem;
    public WorldItem CurrentItem
    {
        get => _currentItem;
        set => _currentItem = value;
    }

    public virtual void TakeDamage(float damage)
    {
        this.Health -= damage;

        if (this.Health <= 0)
        {
            Destroy(this.gameObject);
        }
        Debug.Log("[i] Entity took damage");
    }

    public void HoldItem(WorldItem newItem)
    {
        this.CurrentItem = newItem;
        if (this.CurrentItem == null) return;
       
        this.CurrentItem.Equip(this.itemSocket);
        Debug.Log("[i] Holding item");
    }

    public void UnEquipItem()
    {
        this.CurrentItem.UnEquip();
        this.CurrentItem = null;
        Debug.Log("[i] Unequiping item");
    }

    public void DropItem()
    {
        if (this.CurrentItem != null)
        {
            this.CurrentItem.Drop();
            this.CurrentItem = null;
            Debug.Log("[i] Droping item");
        }
    }

    protected virtual void OnDestroy()
    {
        this.DropItem();
    }
}
