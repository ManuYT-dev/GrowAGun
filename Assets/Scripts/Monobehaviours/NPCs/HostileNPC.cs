using System.Collections.Generic;
using UnityEngine;

public class HostileNPC: BaseNPC
{
    [Header("Hostile Settings")]
    [SerializeField] private float sightRange = 15f;
    [SerializeField] private float chaseSpeed = 12f;
    [SerializeField] private AIState currentState;
    [SerializeField] private EnemyType enemyType;

    private Transform player;
    private bool returningSpawn;
    private bool _hasLOS;
    private bool HasLOS
    {
        get => _hasLOS;
        set
        {
            _hasLOS = value;

            if (value)
            {
                this.currentState = AIState.Chasing;
                this.agent.speed = this.chaseSpeed;
            }
            else
            {
                this.currentState = this.currentState == AIState.Chasing ? AIState.Returning : this.currentState;
                this.agent.speed = this.walkingSpeed;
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
        // Do nothing he is just standing there
    }

    private void HandlePatrol()
    {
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
        if (this.player != null)
        {
            this.agent.SetDestination(this.player.position);
        }
    }

    private void HandleReturning()
    {
        if (this.returningSpawn)
            this.agent.SetDestination(this.respawnLocation);

        else if (this.agent.destination != this.walkingPath[this.currentPathIDX])
            this.agent.SetDestination(this.walkingPath[this.currentPathIDX]);

        if (!this.agent.pathPending && this.agent.remainingDistance <= this.agent.stoppingDistance)
        {
            this.currentState = AIState.Patrolling;
        }
       
    }
}
