using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private GameObject ImpactPrefab;

    #region Instantiate Parameters
    private int Mask;
    private float DamageMultiplier;
    private BulletScriptable Scriptable;
    private QueryTriggerInteraction QueryTrigger;
    #endregion

    #region Runtime Parameters
    private bool Instantiated;
    private float TraveledDistance;
    private Vector3 startPosition;
    #endregion

    #region Unity Functions
    private void Start()
    {
        if (!this.Instantiated)
        {
            Debug.LogWarning("[w] Bullet was not Instantiated deleting bullet");
            Destroy(this.gameObject);
            return;
        }

        this.startPosition = this.transform.position;
    }

    private void Update()
    {
        if (this.Scriptable.MaxDistance <= this.TraveledDistance)
        {
            Destroy(this.gameObject);
            return;
        }

        Ray ray = new(this.transform.position, this.transform.forward);
        float travelDistance = this.Scriptable.Speed * Time.deltaTime;

        this.TraveledDistance += travelDistance;
        this.transform.position += this.transform.forward * travelDistance;

        if (Physics.Raycast(ray, out RaycastHit hitInfo, travelDistance, this.Mask, this.QueryTrigger))
        {
            float maxDistanceSquared = this.Scriptable.MaxDistance * this.Scriptable.MaxDistance;
            if ((this.startPosition - hitInfo.point).sqrMagnitude > maxDistanceSquared)
            {
                Destroy(this.gameObject);
                return;
            }

            if (hitInfo.collider.transform.root.TryGetComponent(out Entity enemy))
            {
                this.HandleHit(enemy);
                Destroy(this.gameObject);
                return;
            }

            Instantiate(this.ImpactPrefab, hitInfo.point, Quaternion.LookRotation(hitInfo.normal));
            Destroy(this.gameObject);
        }
    }
    #endregion

    public void Instantiate(
        int mask,
        BulletScriptable bulletScriptable,
        QueryTriggerInteraction query,
        float damageMultiplier = 1
        )
    {
        this.Mask = mask;
        this.DamageMultiplier = damageMultiplier;
        this.Scriptable = bulletScriptable;
        this.QueryTrigger = query;

        this.Instantiated = true;
    }

    private void HandleHit(Entity enemy)
    {
        enemy.TakeDamage(this.Scriptable.Damage * this.DamageMultiplier);

        if (AudioManager.instance != null && this.Scriptable.HitSound != null)
            AudioManager.instance.PlaySound(this.Scriptable.HitSound);

        Destroy(this.gameObject);
        Debug.Log("[i] Bullet damaged target");
    }
}
