using UnityEngine;

public class Water: BaseBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        other.GetComponent<Player>().TakeDamage(10000f);
    }
}
