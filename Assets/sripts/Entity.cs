using UnityEngine;

public class Entity : MonoBehaviour
{
    [SerializeField] float health = 100;
    [SerializeField] Transform itemSocket;
    public Item CurrentItem { get; private set; } = null;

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

        Transform itemTransform = this.CurrentItem.transform;
        itemTransform.parent = itemSocket;

        itemTransform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
        this.CurrentItem.Equip();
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
