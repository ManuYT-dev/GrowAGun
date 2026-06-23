using UnityEngine;

[CreateAssetMenu(fileName = "BulletScriptable", menuName = "Weapon/BulletScriptable")]
public class BulletScriptable : ScriptableObject
{
    public int GainPerBatch = 0;
    public float Price = 0f; 

    public float Damage = 10f;
    public float MaxDistance = 1000f;
    public float Speed = 150f;

    public AudioDataScriptable ShootSound = null;
    public AudioDataScriptable HitSound = null;

    public BulletID bulletID = BulletID.Null;
    public BulletType bulletType = BulletType.Null;

    public GameObject bulletPrefab;

    public void Shoot(
        Vector3 origin,
        Vector3 direction,
        int mask = Physics.DefaultRaycastLayers,
        QueryTriggerInteraction query = QueryTriggerInteraction.Ignore,
        Attachment Muzzle = null
        )
    {
        Debug.Log("[i] Bullet was shoot");
        
        if (AudioManager.instance != null && this.ShootSound != null)
            AudioManager.instance.PlaySound(this.ShootSound);

        Quaternion rotation = Quaternion.LookRotation(direction);
        GameObject spawnedBullet = Instantiate(this.bulletPrefab, origin, rotation);

        if (spawnedBullet.TryGetComponent(out Bullet bullet))
        {
            float damageMultiplier = Muzzle != null ? Muzzle.damageMultiplier : 1;
            bullet.Instantiate(mask, this, query, damageMultiplier);
        }

        Debug.DrawRay(origin, direction * this.MaxDistance, Color.black, 2f);
    }
}
