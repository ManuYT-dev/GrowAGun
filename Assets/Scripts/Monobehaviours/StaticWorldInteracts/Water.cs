using UnityEngine;

public class Water: BaseBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.TryGetComponent(out Player p))
        {
            p.TakeDamage(10000f);
        }        
    }
}
