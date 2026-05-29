using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using static UnityEngine.GraphicsBuffer;

// Gemini start: How can i force unity to add specific components
[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CapsuleCollider))]
// gemini end
public class NPC: Entity
{
    [Header("NPC Values")]
    [SerializeField] private float walkingSpeed = 10f;
    [SerializeField] private int currentPathIDX = 0;
    [SerializeField] private List<Vector3> walkingPath;

    private bool GettingShot;
    private bool _waiting;
    private bool Waiting
    {
        get => _waiting;
        set
        {
            if (this.agent != null)
                this.agent.isStopped = value;
            _waiting = value;
        }
    }
    private bool reachedEnd
    {
        get => walkingPath != null && walkingPath.Count == currentPathIDX;
    }

    private Coroutine damageTask;
    private Coroutine waitingTask;

    private NavMeshAgent agent;
    private Rigidbody rb;
    private CapsuleCollider Collider;

    private void Awake()
    {
        this.agent = this.GetComponent<NavMeshAgent>();
        this.rb = this.GetComponent<Rigidbody>();
        this.Collider = this.GetComponent<CapsuleCollider>();

        this.rb.isKinematic = true;
        this.rb.useGravity = false;

        this.agent.obstacleAvoidanceType = ObstacleAvoidanceType.LowQualityObstacleAvoidance; // gemini prompt: how can i increase performance when using NavMeshAgent

        this.walkingPath = walkingPath != null ? this.walkingPath : new();
    }

    public void Start()
    {
        if (this.walkingPath.Count > 0)
        {
            this.agent.SetDestination(this.walkingPath[currentPathIDX]);
        }
    }

    private void Update()
    {
        if (this.Waiting)
            return;
        this.Walk();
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
            this.Despawn();
            return;
        }

        if (this.GettingShot)
            return;

        this.agent.SetDestination(this.walkingPath[currentPathIDX]);
        this.waitingTask = GlobalVariables.Instance.gameManager.StartCoroutine(this.Wait());
    }

    private IEnumerator Wait(float Time = 5f)
    {
        this.Waiting = true;
        yield return new WaitForSeconds(Time);
        this.Waiting = false;
    }
    
    private IEnumerator gettingShotTimer(float Time = 3f)
    {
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
    }

    private void Despawn()
    {
        Destroy(this.gameObject);
    }
}
