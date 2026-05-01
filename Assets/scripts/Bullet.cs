using Autodesk.Fbx;
using UnityEngine;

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
        int mask = Physics.IgnoreRaycastLayer, QueryTriggerInteraction query = QueryTriggerInteraction.Ignore)
    {
        // Physics.DefaultRaycastLayers erlaubt alle Layer kann aber verwendet werden um besser zu filtern
        // z.B. kann ein Objekt einen Tag player haben und wenn man player filtert gehen rays durch ihn durch
        // QueryTriggerInteraction.Ignore ignoriert alle Collider die isTrigger an haben
        Ray gunRay = new(origin, direction * this.MaxDistance);
        if (Physics.Raycast(gunRay, out RaycastHit hitInfo, this.MaxDistance, mask, query))
        {
            if (hitInfo.collider.gameObject.TryGetComponent(out Entity enemy))
            {
                enemy.TakeDamage(this.Damage);
            }
        }

        //Debuging
        Debug.DrawRay(origin, direction * this.MaxDistance, Color.black, 10f);
        Debug.Log("Shooting");
        Debug.Log(origin);
        Debug.Log(direction);
    }
}
