using UnityEngine;

[CreateAssetMenu(fileName = "BulletScriptable", menuName = "Weapon/BulletScriptable")]
public class BulletScriptable : ScriptableObject
{
    public float Damage = 10f;
    public float MaxDistance = 1000f;

    public AudioDataScriptable ShootSound = null;
    public AudioDataScriptable HitSound = null;

    public BulletID bulletID = BulletID.Null;
    public BulletType bulletType = BulletType.Null;

    public void Shoot(
        Vector3 origin,
        Vector3 direction,
        int mask = Physics.DefaultRaycastLayers,
        QueryTriggerInteraction query = QueryTriggerInteraction.Ignore,
        Attachment Muzzle = null)
    {
        Debug.Log("[i] Bullet was shoot");
        
        if (AudioManager.instance != null && this.ShootSound != null)
            AudioManager.instance.PlaySound(this.ShootSound);

        // Physics.DefaultRaycastLayers erlaubt alle Layer kann aber verwendet werden um besser zu filtern
        // z.B. kann ein Objekt einen Tag player haben und wenn man player filtert gehen rays durch ihn durch
        // QueryTriggerInteraction.Ignore ignoriert alle Collider die isTrigger an haben

        Ray gunRay = new(origin, direction);
        if (Physics.Raycast(gunRay, out RaycastHit hitInfo, this.MaxDistance, mask, query))
        {
            if (hitInfo.collider.transform.root.TryGetComponent(out Entity enemy))
            {
                this.HandleHit(enemy, Muzzle);
            }
        }
        Debug.DrawRay(origin, direction * this.MaxDistance, Color.black, 2f);
    }

    #region privates
    private void HandleHit(Entity enemy, Attachment Muzzle = null)
    {
        float damageMultiplier = Muzzle != null ? Muzzle.damageMultiplier : 1;
        enemy.TakeDamage(this.Damage * damageMultiplier);

        if (AudioManager.instance != null && this.HitSound != null)
            AudioManager.instance.PlaySound(this.HitSound);

        Debug.Log("[i] Bullet damaged target");
    }

    private void DrawShoot()
    {

    }
    #endregion
}
