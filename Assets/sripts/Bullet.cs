using Unity.VectorGraphics;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float damage = 10;
    public float speed = 0;
    public void Init(float damage, float speed)
    {
        this.damage = damage;
        this.speed = speed;
    }

    void Start()
    {
        
        // Bullet hier hinzufügen
    }

    void Update()
    {
        // Bullet hier bewegen
    }

    void OnTriggerEnter(Collider other)
    {
        Entity entity = other.GetComponent<Entity>();
        if (entity != null)
        {
            entity.TakeDamage(10);
        }
        Destroy(this.gameObject);
        Debug.Log("Triggered");
    }
}
