using UnityEngine;

public class Entity : MonoBehaviour
{
    [SerializeField] float health = 100;
    [SerializeField] Transform itemSocket;
    public Transform Foot;
    public Item CurrentItem;

    public void TakeDamage(float damage)
    {
        this.health -= damage;

        if (this.health <= 0)
        {
            Destroy(this.gameObject);
        }
    }

    public void HoldItem(Item newItem)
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
