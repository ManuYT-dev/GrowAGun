using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] float damage = 10;
    [SerializeField] float speed = 10;
    [SerializeField] float delete_after = 10;

    void Start()
    {
        Destroy(this.gameObject, this.delete_after);
        this.GetComponent<Rigidbody>().linearVelocity = transform.forward * this.speed;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent(out Renderer _)) return;  // Falls es nur einen invisible Collider trifft, soll nichts passieren.

        if (other.TryGetComponent(out Entity entity))
        {
            entity.TakeDamage(this.damage);
        }
        Destroy(this.gameObject);
    }
}
