using UnityEngine;

public class Entity : BaseBehaviour
{
    [SerializeField] private Transform itemSocket;
    [SerializeField] private Transform Foot;
    [SerializeField] private LayerMask whatToShoot;

    [SerializeReference] private WorldItem _currentItem;
    public WorldItem CurrentItem
    {
        get => this._currentItem;
        private set
        {
            this._currentItem = value;

            // Set weapon hit layers so it only hits whats needed to hit
            if (this._currentItem != null)
            {
                if (this._currentItem.ItemData == null)
                    this._currentItem.Start();

                if (this._currentItem.ItemData is Weapon weapon)
                    weapon.hitLayers = this.whatToShoot;
            }
        }
    }

    [SerializeField] private float _health;
    public float Health
    {
        get { return _health; }
        set { _health = value; }
    }

    public virtual void TakeDamage(float damage)
    {
        this.Health -= damage;

        if (this.Health <= 0)
        {
            this.DestroyEntity();
        }
        Debug.Log("[i] Entity took damage");
    }

    public void HoldItem(WorldItem newItem)
    {
        this.CurrentItem = newItem;
        if (this.CurrentItem == null)
            return;
       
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

    protected virtual void DestroyEntity()
    {
        Destroy(this.gameObject);
    }
}
