using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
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
    [SerializeField] private float walkingSpeed = 10f;
    [SerializeField] private int currentPathIDX = 0;
    [SerializeField] private List<Vector3> walkingPath;

    // Static values
    private bool Instantiated;
    private bool GettingShot;
    private bool Despawning;
    private bool _waiting;
    private bool Waiting
    {
        get => _waiting;
        set
        {
            if (this.agent != null && !this.gameObject.IsDestroyed())
                this.agent.isStopped = value;
            _waiting = value;
        }
    }
    private bool reachedEnd
    {
        get => walkingPath != null && walkingPath.Count == currentPathIDX;
    }
    private Vector3 respawnLocation;

    private Coroutine damageTask;
    private Coroutine waitingTask;

    private NavMeshAgent agent;
    private Rigidbody rb;

    private void Awake()
    {
        this.agent = this.GetComponent<NavMeshAgent>();
        this.rb = this.GetComponent<Rigidbody>();

        this.rb.isKinematic = true;
        this.rb.useGravity = false;

        this.agent.obstacleAvoidanceType = ObstacleAvoidanceType.LowQualityObstacleAvoidance; // gemini prompt: how can i increase performance when using NavMeshAgent
        Debug.Log("[i] Succesfully awaked a new BaseNPC");
    }

    private void Start()
    {
        if (!this.Instantiated)
            this.Instantiate(this.transform.position, this.walkingPath);

        if (this.walkingPath.Count > 0)
        {
            this.agent.SetDestination(this.walkingPath[currentPathIDX]);
        }
        Debug.Log("[i] Succesfully started a new BaseNPC");
    }

    public void Instantiate(Vector3 spawnPosition, List<Vector3> walkingsPaths)
    {
        this.transform.position = spawnPosition != null ? spawnPosition : this.transform.position;
        this.walkingPath = walkingsPaths ?? new List<Vector3>(); // Returns left side if its not null otherwise right side
        this.Instantiated = true;
        Debug.Log("[i] Succesfully instantiated a new BaseNPC");
    }

    private void Update()
    {
        if (this.Waiting)
            return;
        this.Walk();
    }

    private void OnDestroy()
    {
        this.agent = null;
        if (!this.Despawning)
            GlobalVariables.Instance.gameManager.StartCoroutine(this.Respawn());
    }

    public override void TakeDamage(float damage)
    {
        base.TakeDamage(damage);
        this.damageTask = GlobalVariables.Instance.gameManager.StartCoroutine(this.gettingShotTimer());
    }

    private void Walk()
    {
        // NavMeshAgent my GOAT ♥️ he handles ALL the movement i only need to give him the end path, speed and thats it
        this.agent.speed = this.GettingShot ? this.walkingSpeed * 2 : this.walkingSpeed; 

        if (!this.agent.pathPending && this.agent.remainingDistance <= this.agent.stoppingDistance)
        {
            this.ReachedCheckpoint();
        }
    }

    private void ReachedCheckpoint()
    {
        this.currentPathIDX++;
        if (this.reachedEnd)
        {
            GlobalVariables.Instance.gameManager.StartCoroutine(this.Respawn());
            return;
        }

        this.agent.SetDestination(this.walkingPath[currentPathIDX]);

        if (this.GettingShot)
            return;
        
        this.waitingTask = GlobalVariables.Instance.gameManager.StartCoroutine(this.Wait());
        Debug.Log("[i] New checkpoint reached");
    }

    private IEnumerator Wait(float Time = 5f)
    {
        Debug.Log("[i] Started waiting");
        this.Waiting = true;
        yield return new WaitForSeconds(Time);
        this.Waiting = false;
        Debug.Log("[i] Finished waiting");
    }
    
    private IEnumerator gettingShotTimer(float Time = 10f)
    {
        Debug.Log("[i] Started gettingShotTimer");
        if (this.damageTask != null)
        {
            GlobalVariables.Instance.gameManager.StopCoroutine(this.damageTask);
            this.damageTask = null;
        }

        if (this.waitingTask != null)
        {
            GlobalVariables.Instance.gameManager.StopCoroutine(this.waitingTask);
            this.waitingTask = null;
        }

        this.Waiting = false;
        this.GettingShot = true;
        yield return new WaitForSeconds(Time);
        this.GettingShot = false;
        Debug.Log("[i] Finished gettingShotTimer");

    }

    private IEnumerator Respawn(float respawnAfter = 10f)
    {
        Debug.Log("[i] Started respawning");
        // Later on replace something with the new walking path and the position with the spawn
        //this.walkingPath = something;
        //this.transform.position = something.position;
        this.Despawn();

        yield return new WaitForSeconds(respawnAfter);

        GameObject newNPC = Instantiate(IDToPrefab.GetPrefab(PrefabID.BaseNPC));
        newNPC.GetComponent<BaseNPC>().Instantiate(this.respawnLocation, this.walkingPath);
        Debug.Log("[i] Finished respawning");
    }

    private void Despawn()
    {
        this.Despawning = true;
        Destroy(this.gameObject);

        if (this.damageTask != null)
        {
            GlobalVariables.Instance.gameManager.StopCoroutine(this.damageTask);
            this.damageTask = null;
        }

        if (this.waitingTask != null)
        {
            GlobalVariables.Instance.gameManager.StopCoroutine(this.waitingTask);
            this.waitingTask = null;
        }
        Debug.Log("[i] BaseNPC despawned");
    }
}
