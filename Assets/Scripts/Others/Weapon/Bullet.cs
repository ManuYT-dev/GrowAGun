using UnityEngine;

[System.Serializable]
public class Bullet: Item
{
    public float Damage { get; private set; }
    public float MaxDistance { get; private set; }
    public Attachment Muzzle;

    public Bullet(float damage, float maxDistance)
    {
        this.Damage = damage;
        this.MaxDistance = maxDistance;
        Debug.Log("[i] New bullet created");
    }

    public void Shoot(
        Vector3 origin,
        Vector3 direction,
        int mask = Physics.DefaultRaycastLayers,
        QueryTriggerInteraction query = QueryTriggerInteraction.Ignore,
        AudioDataScriptable shootSound = null)
    {
        Debug.Log("[i] Bullet was shoot");

        if (AudioManager.instance != null && shootSound != null)
            AudioManager.instance.PlaySound(shootSound);

        // Physics.DefaultRaycastLayers erlaubt alle Layer kann aber verwendet werden um besser zu filtern
        // z.B. kann ein Objekt einen Tag player haben und wenn man player filtert gehen rays durch ihn durch
        // QueryTriggerInteraction.Ignore ignoriert alle Collider die isTrigger an haben

        Ray gunRay = new(origin, direction);
        if (Physics.Raycast(gunRay, out RaycastHit hitInfo, this.MaxDistance, mask, query))
        {
            if (hitInfo.collider.TryGetComponent(out Entity enemy))
            {
                enemy.TakeDamage(this.Damage * (this.Muzzle != null ? this.Muzzle.damageMultiplier : 1));
                Debug.Log("[i] Bullet damaged target");
            }
        }
        Debug.DrawRay(origin, direction * this.MaxDistance, Color.black, 2f);
    }
}
