using UnityEngine;

public class Entity : MonoBehaviour
{
    public float health { get; private set; } = 100;
    [SerializeField] private Transform itemSocket;
    public Transform Foot;
    public WorldItem CurrentItem { get; private set; }

    public void TakeDamage(float damage)
    {
        this.health -= damage;

        if (this.health <= 0)
        {
            Destroy(this.gameObject);
        }
    }

    public void HoldItem(WorldItem newItem)
    {
        this.CurrentItem = newItem;
        if (this.CurrentItem == null) return;
       
        this.CurrentItem.Equip(this.itemSocket);
    }

    public void DropItem()
    {
        if (this.CurrentItem != null)
        {
            this.CurrentItem.Drop();
            this.CurrentItem = null;
        }
    }
}
