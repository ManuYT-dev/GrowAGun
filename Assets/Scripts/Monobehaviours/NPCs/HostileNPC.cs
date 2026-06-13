using UnityEngine;

public class HostileNPC: BaseNPC
{
    #region Inspector Variables
    [Header("Hostile Settings")]

    [SerializeField] private float shootingRange = 15f;
    [SerializeField] private float sightRange = 30f;
    [SerializeField] private float chaseSpeed = 12f;
    [SerializeField] private float waitUntilReturn = 5f;
    [SerializeField] private AIState currentState;
    [SerializeField] private EnemyType enemyType;

    [Header("Combat Settings")]

    [SerializeField] private float maxSpreadDegrees = 10f;
    #endregion

    #region Runtime Variables
    private bool returningSpawn;
    private Transform player;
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
    #endregion

    protected override void Start()
    {
        base.Start();

        if (!this.Instantiated)
            this.Instantiate(this.transform.position, this.walkingPath);

        // Override walking speed for hostile NPC�s
        this.walkingSpeed = 6f;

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
        // Return if player isnt set or the distance is bigger than LOS (Line Of Sight) range
        float sightSquared = this.sightRange * this.sightRange; // We use * because its faster than Math.Pow()
        if (this.player == null || (this.transform.position - this.player.position).sqrMagnitude > sightSquared) // sqrMagnitude because PCs hate roots
        {
            this.HasLOS = false;
            return;
        }

        Vector3 startPoint = this.transform.position + Vector3.up;
        Vector3 endPoint = this.player.transform.Find("Main").position;

        // Linecast cause we already check if he is close enough
        if (Physics.Linecast(startPoint, endPoint, out RaycastHit hitInfo, Physics.AllLayers, QueryTriggerInteraction.Ignore))
        {
            this.HasLOS =
                hitInfo.transform.CompareTag("Player") ||
                hitInfo.transform.root.CompareTag("Player");

            this.Waiting = !this.HasLOS && this.Waiting;
        }
        else
        {
            Debug.DrawLine(startPoint, endPoint, Color.yellow);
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
            if (this.returningSpawn) // Reset so he repeats the route
            {
                this.currentPathIDX = 0;
                this.returningSpawn = false;
                this.agent.SetDestination(this.walkingPath[currentPathIDX]);
                this.waitingTask = GlobalVariables.Instance.gameManager.StartCoroutine(this.Wait());
                return;
            }

            this.currentPathIDX++;
            if (this.currentPathIDX >= this.walkingPath.Count)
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
            if (this.TargetInShootingRange(this.player.position, this.shootingRange))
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
                if (this.enemyType == EnemyType.Swarm)
                {
                    return;
                }

                Debug.Log("[i] Lost the player completely. Returning to post.");
                this.currentState = AIState.Returning;
                this.agent.speed = this.walkingSpeed;

                GlobalVariables.Instance.gameManager.StartCoroutine(this.Wait(this.waitUntilReturn));
            }
        }
    }

    private void HandleShooting()
    {
        if (!this.HasLOS || !this.TargetInShootingRange(this.player.position, this.shootingRange))
        {
            this.currentState = AIState.Chasing;
            return;
        }

        this.agent.SetDestination(this.transform.position);

        Vector3 lookPos = this.player.position;
        lookPos.y = this.transform.position.y;
        this.transform.LookAt(lookPos);

        if (this.CurrentItem.ItemData is Weapon weapon && weapon.ReadyToShot)
        {
            Vector3 shootStartPos = this.transform.position;
            Vector3 targetPos = this.player.position;

            Vector3 shootDirection = (targetPos - shootStartPos).normalized;

            if (weapon.currentAmmoCount == 0)
            {
                BulletScriptable[] bullets = IDToBullet.GetBulletsByType(weapon.AllowedAmmoType);

                if (bullets == null || bullets.Length == 0)
                {
                    return;
                }
                weapon.Reload(5000, bullets[0]);
            }

            weapon.Shoot(shootStartPos, shootDirection, spread: this.maxSpreadDegrees);
        }
    }

    private void HandleReturning()
    {
        if (this.HasLOS)
        {
            this.currentState = AIState.Chasing;
            return;
        }

        if (this.walkingPath == null || this.walkingPath.Count == 0) // NPC thats guarding has no path so he just chills
        {
            this.agent.SetDestination(this.respawnLocation);
            if (!this.agent.pathPending && this.agent.remainingDistance <= this.agent.stoppingDistance)
            {
                this.currentState = AIState.Guarding;
            }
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
        return offset.sqrMagnitude <= (targetRange * targetRange);

    }
}
