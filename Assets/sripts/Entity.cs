using UnityEngine;

public class Entity : MonoBehaviour
{
    public float health = 100;
    [SerializeField] private Transform itemSocket;
    [SerializeField] private Item currentItem;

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

            currentItem.isEquipped = true;
            currentItem.isOnGround = false;
        }
    }

    public void DropItem()
    {
        if (this.currentItem != null)
        {
            this.currentItem.Drop();
        }
    }
}
