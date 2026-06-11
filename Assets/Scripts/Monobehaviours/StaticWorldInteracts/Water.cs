using UnityEngine;

public class Water: BaseBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other is Player)
        {
            other.GetComponent<Player>().TakeDamage(10000f);
        }        
    }
}
