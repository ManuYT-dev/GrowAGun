using Newtonsoft.Json;
using UnityEngine;

public class Entity : BaseBehaviour
{
    #region Variables
    [Header("Entity Values")]
    [SerializeField] public Transform Hand;
    [SerializeField] public Transform Foot;

    [SerializeField] private LayerMask whatToShoot;
    [SerializeReference] private WorldItem _currentItem;
    #endregion

    #region Properties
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

    [JsonProperty] [SerializeField] protected float _health;
    [JsonIgnore] public virtual float Health
    {
        get => _health;
        protected set => _health = value;
    }
    #endregion

    #region Unity Functions
    protected virtual void OnDestroy()
    {
        this.DropItem();
    }
    #endregion

    #region Item Handling
    public void HoldItem(WorldItem newItem)
    {
        this.CurrentItem = newItem;
        if (this.CurrentItem == null)
            return;
       
        this.CurrentItem.Equip(this.Hand);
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
    #endregion

    #region Virtuals
    public virtual void TakeDamage(float damage)
    {
        this.Health -= damage;

        if (this.Health <= 0)
        {
            this.DestroyEntity();
        }
        Debug.Log("[i] Entity took damage");
    }

    public virtual void Load(EntitySerialize entitySerialize)
    {
        this.Health = entitySerialize.Health;
        this.prefabID = entitySerialize.prefabID;

        this.transform.SetPositionAndRotation(entitySerialize.Position.ToVector3(), entitySerialize.Rotation.ToQuaternion());
    }

    protected virtual void DestroyEntity()
    {
        Destroy(this.gameObject);
    }
    #endregion
}
