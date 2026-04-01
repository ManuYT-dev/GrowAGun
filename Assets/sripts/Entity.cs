using UnityEngine;

public class Entity : MonoBehaviour
{
    public float health = 100;
    public Item currentItem;
    [SerializeField] private Transform itemSocket;

    public void Init(float health)
    {
        this.health = health;
    }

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
        this.currentItem = newItem;
        if (this.currentItem != null)
        {
            Transform itemTransform = currentItem.transform;
            itemTransform.SetParent(itemSocket);

            itemTransform.localPosition = Vector3.zero;
            itemTransform.localRotation = Quaternion.identity;

            currentItem.Equip();
        }
    }

    public void DropItem()
    {
        if (this.currentItem != null)
        {
            this.currentItem.transform.parent = null;
            this.currentItem.Drop();
        }
    }
}
