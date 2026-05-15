using UnityEngine;

[System.Serializable]
public class Bullet
{
    public float Damage { get; private set; }
    public float MaxDistance { get; private set; }

    public Bullet(float damage, float maxDistance)
    {
        this.Damage = damage;
        this.MaxDistance = maxDistance;
    }

    public void Shoot(Vector3 origin, Vector3 direction,
        int mask = Physics.DefaultRaycastLayers, QueryTriggerInteraction query = QueryTriggerInteraction.Ignore)
    {
        // Physics.DefaultRaycastLayers erlaubt alle Layer kann aber verwendet werden um besser zu filtern
        // z.B. kann ein Objekt einen Tag player haben und wenn man player filtert gehen rays durch ihn durch
        // QueryTriggerInteraction.Ignore ignoriert alle Collider die isTrigger an haben

        Ray gunRay = new(origin, direction);
        if (Physics.Raycast(gunRay, out RaycastHit hitInfo, 1000f, mask, query))
        {
            // Debug.Log("Hit target");
            if (hitInfo.collider.TryGetComponent(out Entity enemy))
            {
                enemy.TakeDamage(this.Damage);
                // Debug.Log("Target is damaged");
            }
        }
        // Debuging
        Debug.DrawRay(origin, direction, Color.black, 10f);
    }
}
