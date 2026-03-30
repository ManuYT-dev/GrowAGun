using Unity.VectorGraphics;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float damage = 10;
    public float speed = 10;
    public float delete_after = 10;
    private Collider parent_collider;  // Damit die Bullet nicht in der Waffe explodiert

    public void Init(float damage, float speed)
    {
        this.damage = damage;
        this.speed = speed;
    }

    void Start()
    {
        Destroy(this.gameObject, delete_after);
        this.GetComponent<Rigidbody>().linearVelocity = transform.forward * this.speed;
    }

    public void SetParentCollider(Collider collider)
    {
        this.parent_collider = collider;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other == this.parent_collider) return;

        Entity entity = other.GetComponent<Entity>();
        if (entity != null)
        {
            entity.TakeDamage(10);
        }
        Destroy(this.gameObject);
    }
}
