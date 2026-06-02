using UnityEngine;

public class HostileNPC: BaseNPC
{
    [Header("Hostile Settings")]
    [SerializeField] private float sightRange = 15f;
    [SerializeField] private float chaseSpeed = 12f;
    [SerializeField] private AIState currentState;
    [SerializeField] private EnemyType enemyType;

    [Header("Combat Settings")]
    [SerializeField] private float fireRate = 0.5f; 
    [SerializeField] private float shootingAngle = 30f;

    private Transform player;
    private float nextFireTime;
    private bool returningSpawn;

    private Vector3 lastKnownPlayerPosition;

    private bool _hasLOS;
    private bool HasLOS
    {
        get => _hasLOS;
        set
        {
            _hasLOS = value;

            if (value)
            {
                this.lastKnownPlayerPosition = player.position;
            }
        }
    }

    private void Start()
    {
        if (!this.Instantiated)
            this.Instantiate(this.transform.position, this.walkingPath);

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            this.player = playerObj.transform;
        }
        else
        {
            Debug.LogWarning("[w] No player found LOS fill not be checked");
        }

        if (this.enemyType == EnemyType.Swarm)
        {
            this.currentState = AIState.Chasing;
        }

        else if (this.walkingPath.Count == 0)
        {
            this.currentState = AIState.Guarding;
        }

        else
        {
            this.currentState = AIState.Patrolling;
            this.agent.SetDestination(this.walkingPath[this.currentPathIDX]);
        }

        Debug.Log("[i] Successfully started a new HostileNPC");
    }

    protected override void Update()
    {
        this.CheckLos();

        if (this.Waiting)
        {
            return;
        }

        switch (this.currentState)
        {
            case AIState.Guarding:
                this.HandleGuard();
                break;

            case AIState.Patrolling:
                this.HandlePatrol();
                break;

            case AIState.Chasing:
                this.HandleChase();
                break;

            case AIState.Shooting:
                this.HandleShooting();
                break;

            case AIState.Returning:
                this.HandleReturning();
                break;
        }
    }

    private void CheckLos()
    {
        // Return if player isnt set or the distance is bigger than LOS range
        if (this.player == null || Vector3.Distance(this.transform.position, this.player.position) > this.sightRange)
        {
            this.HasLOS = false;
            return;
        }

        Vector3 startPoint = this.transform.position + Vector3.up;
        Vector3 endPoint = this.player.position + Vector3.up;

        if (Physics.Linecast(startPoint, endPoint, out RaycastHit hitInfo, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            this.HasLOS = hitInfo.transform.CompareTag("Player");
            this.Waiting = !this.HasLOS && this.Waiting;
        }
    }

    private void HandleGuard()
    {
        if (this.HasLOS)
        {
            this.currentState = AIState.Chasing;
            return;
        }
    }

    private void HandlePatrol()
    {
        this.agent.speed = this.walkingSpeed;
        if (this.HasLOS)
        {
            this.currentState = AIState.Chasing;
            return;
        }

        if (this.walkingPath.Count == 0)
        {
            this.currentState = AIState.Guarding;
        }

        if (!this.agent.pathPending && this.agent.remainingDistance <= this.agent.stoppingDistance)
        {
            if (this.returningSpawn)
            {
                GlobalVariables.Instance.gameManager.StartCoroutine(this.Respawn(PrefabID.HostileNPC, 10f));
                return;
            }

            this.currentPathIDX++;
            if (this.currentPathIDX == this.walkingPath.Count)
            {
                this.returningSpawn = true;
                this.agent.SetDestination(this.respawnLocation);
                this.waitingTask = GlobalVariables.Instance.gameManager.StartCoroutine(this.Wait());
                return;
            }
            this.agent.SetDestination(this.walkingPath[currentPathIDX]);

            this.waitingTask = GlobalVariables.Instance.gameManager.StartCoroutine(this.Wait());
            Debug.Log("[i] New checkpoint reached");
        }
    }

    private void HandleChase()
    {
        this.agent.speed = this.chaseSpeed;

        if (this.HasLOS)
        {
            if (this.TargetInShootingRange(this.player.position, this.sightRange))
            {
                this.currentState = AIState.Shooting;
                return;
            }
            this.agent.SetDestination(this.player.position);
        }
        else
        {
            this.agent.SetDestination(this.lastKnownPlayerPosition);

            if (!this.agent.pathPending && this.agent.remainingDistance <= this.agent.stoppingDistance)
            {
                Debug.Log("[i] Lost the player completely. Returning to post.");
                this.currentState = AIState.Returning;
                this.agent.speed = this.walkingSpeed;
            }
        }
    }

    private void HandleShooting()
    {
        if (!this.HasLOS || !this.TargetInShootingRange(this.player.position, this.sightRange))
        {
            this.currentState = AIState.Chasing;
            return;
        }

        Vector3 offsetToPlayer = this.player.position - this.transform.position;

        this.agent.SetDestination(this.transform.position);

        Vector3 directionToPlayer = offsetToPlayer.normalized;
        directionToPlayer.y = 0;

        Vector3 currentForward = this.transform.forward;
        currentForward.y = 0;

        float angleToPlayer = Vector3.Angle(currentForward, directionToPlayer);

        if (angleToPlayer > this.shootingAngle)
        {
            Vector3 lookPos = this.player.position;
            lookPos.y = this.transform.position.y;
            this.transform.LookAt(lookPos);
        }
        else
        {
            if (Time.time >= this.nextFireTime)
            {
                Debug.Log("[!] BANG! Cop fired at the player.");
                if (this.CurrentItem.ItemData is Weapon weapon)
                {
                    Vector3 shootStartPos = this.transform.position + Vector3.up;
                    Vector3 targetPos = this.player.position + Vector3.up;
                    Vector3 shootDirection = (targetPos - shootStartPos).normalized;
                    if (weapon.currentAmmoCount == 0)
                    {
                        weapon.Reload(weapon.magazine.MaxAmmo, weapon.magazine.AmmoType);
                    }
                    weapon.Shoot(this.transform.position, shootDirection);
                }

                this.nextFireTime = Time.time + this.fireRate;
            }
        }
    }

    private void HandleReturning()
    {
        if (this.HasLOS)
        {
            this.currentState = AIState.Chasing;
            return;
        }

        if (this.returningSpawn)
            this.agent.SetDestination(this.respawnLocation);

        else if (this.agent.destination != this.walkingPath[this.currentPathIDX])
            this.agent.SetDestination(this.walkingPath[this.currentPathIDX]);

        if (!this.agent.pathPending && this.agent.remainingDistance <= this.agent.stoppingDistance)
        {
            this.currentState = AIState.Patrolling;
        }  
    }

    private bool TargetInShootingRange(Vector3 targetPosition, float targetRange)
    {
        Vector3 offset = targetPosition - this.transform.position;
        if (offset.sqrMagnitude <= (targetRange * targetRange))
        {
            return true;
        }
        return false;
    }
}
