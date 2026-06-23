using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

// Gemini start: How can i force unity to add specific components
[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CapsuleCollider))]
// gemini end

public class BaseNPC: Entity
{
    [Header("NPC Values")]
    [SerializeField] protected float walkingSpeed = 6f;
    [SerializeField] protected Vector3 respawnLocation;
    [SerializeField] protected List<Vector3> walkingPath;
    [Tooltip("The ID for the item that the entity spawns with")]
    [SerializeField] public PrefabID itemPrefab; // Item the entity spawns with

    // Static values
    protected int currentPathIDX = 0;
    protected bool Despawning;
    protected bool Instantiated;
    protected bool _waiting;
    protected bool Waiting
    {
        get => _waiting;
        set
        {
            if (this.agent != null && this.agent.isOnNavMesh)
                this.agent.isStopped = value;
            _waiting = value;
        }
    }

    protected Coroutine waitingTask;

    protected NavMeshAgent agent;
    protected Rigidbody rb;

    public virtual void Instantiate(Vector3 spawnPosition)
    {
        this.transform.position = spawnPosition != null ? spawnPosition : this.transform.position;
        this.respawnLocation = spawnPosition;
        this.Instantiated = true;

        // Force restart agent because he is like a old car
        this.agent.enabled = false;
        this.agent.enabled = true;

        Debug.Log("[i] Succesfully instantiated a new BaseNPC");
    }

    public virtual void Instantiate(Vector3 spawnPosition, List<Vector3> paths)
    {
        this.Instantiate(spawnPosition);
        this.walkingPath = paths ?? new List<Vector3>();
    }

    private void Awake()
    {
        this.agent = this.GetComponent<NavMeshAgent>();
        this.rb = this.GetComponent<Rigidbody>();

        this.rb.isKinematic = true;
        this.rb.useGravity = false;

        this.agent.obstacleAvoidanceType = ObstacleAvoidanceType.LowQualityObstacleAvoidance; // gemini prompt: how can i increase performance when using NavMeshAgent
        this.agent.stoppingDistance = 0.5f;
        this.agent.autoBraking = true;

        this.agent.speed = this.walkingSpeed;

        Debug.Log("[i] Succesfully awaked a new BaseNPC");
    }

    protected virtual void Start()
    {
        if (this.itemPrefab != PrefabID.Null)
        {
            if (!IDToPrefab.TryGetPrefab(this.itemPrefab, out GameObject item))
            {
                return;
            }

            if (!item.TryGetComponent(out WorldItem _))
            {
                Debug.Log($"[w] Object with PrefabID \"{this.prefabID}\" has no held item");
                return;
            }

            WorldItem worldItem = Instantiate(item).GetComponent<WorldItem>();
            this.HoldItem(worldItem);
        }
        Debug.Log("Handled adding items to NPC");
    }

    protected virtual void Update()
    {
        if (this.Waiting)
            return;
        this.Walk();
    }

    protected virtual void Walk()
    {
        // NavMeshAgent my GOAT ♥️ he handles ALL the movement i only need to give him the end path, speed and thats it
    }

    protected IEnumerator Wait(float Time = 5f)
    {
        Debug.Log("[i] Started waiting");
        this.Waiting = true;
        yield return new WaitForSeconds(Time);
        this.Waiting = false;
        Debug.Log("[i] Finished waiting");
    }

    protected virtual IEnumerator Respawn(PrefabID NPC_ID, float respawnAfter = 10f)
    {
        Debug.Log("[i] Started respawning");
        // Later on replace something with the new walking path and the position with the spawn
        //this.walkingPath = something;
        //this.transform.position = something.position;
        this.Despawn();

        yield return new WaitForSeconds(respawnAfter);

        GameObject newNPC = Instantiate(IDToPrefab.GetPrefab(NPC_ID), this.respawnLocation, Quaternion.identity);
        newNPC.GetComponent<BaseNPC>().Instantiate(this.respawnLocation, this.walkingPath);
        Debug.Log("[i] Finished respawning");
    }

    protected virtual void Despawn()
    {
        this.Despawning = true;
        Destroy(this.gameObject);

        if (this.waitingTask != null)
        {
            GlobalVariables.Instance.gameManager.StopCoroutine(this.waitingTask);
            this.waitingTask = null;
        }

        Debug.Log("[i] BaseNPC despawned");
    }
}
