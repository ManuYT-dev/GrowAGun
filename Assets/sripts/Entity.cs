using UnityEngine;

public class Entity : MonoBehaviour
{
    public float health = 100;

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
}
