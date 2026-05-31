using System.Collections;
using UnityEngine;

public class CivilianNPC: BaseNPC
{
    [Header("Civilian Settings")]
    [SerializeField] private bool GettingShot;

    private Coroutine damageTask;
    private bool reachedEnd
    {
        get => walkingPath != null && walkingPath.Count == currentPathIDX;
    }

    private void Start()
    {
        if (!this.Instantiated)
            this.Instantiate(this.transform.position, this.walkingPath);

        if (this.walkingPath.Count > 0)
            this.agent.SetDestination(this.walkingPath[currentPathIDX]);
        else
        {
            this.Despawn();
            Debug.Log("[i] Despawning Civilian because he has no path");
        }
        Debug.Log("[i] Succesfully started a new CivilianNPC");
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        this.agent = null;
        if (!this.Despawning)
            GlobalVariables.Instance.gameManager.StartCoroutine(this.Respawn(PrefabID.CivilianNPC));
    }

    private void ReachedCheckpoint()
    {
        this.currentPathIDX++;
        if (this.reachedEnd)
        {
            GlobalVariables.Instance.gameManager.StartCoroutine(this.Respawn(PrefabID.CivilianNPC));
            return;
        }

        this.agent.SetDestination(this.walkingPath[currentPathIDX]);

        if (this.GettingShot)
            return;

        this.waitingTask = GlobalVariables.Instance.gameManager.StartCoroutine(this.Wait());
        Debug.Log("[i] New checkpoint reached");
    }

    protected override void Walk()
    {
        base.Walk();

        if (!this.agent.pathPending)
        {
            Vector3 distanceToTarget = this.agent.destination - this.transform.position;

            if (distanceToTarget.sqrMagnitude <= (this.agent.stoppingDistance * this.agent.stoppingDistance))
            {
                this.ReachedCheckpoint();
            }
        }
    }

    private IEnumerator gettingShotTimer(float Time = 10f)
    {
        Debug.Log("[i] Started gettingShotTimer");
        if (this.waitingTask != null)
        {
            GlobalVariables.Instance.gameManager.StopCoroutine(this.waitingTask);
            this.waitingTask = null;
        }

        this.Waiting = false;
        this.GettingShot = true;
        this.agent.speed = this.walkingSpeed * 2;

        yield return new WaitForSeconds(Time);

        this.GettingShot = false;
        this.agent.speed = this.walkingSpeed;

        Debug.Log("[i] Finished gettingShotTimer");
    }

    public override void TakeDamage(float damage)
    {
        if (this.damageTask != null)
        {
            GlobalVariables.Instance.gameManager.StopCoroutine(this.damageTask);
            this.damageTask = null;
        }

        base.TakeDamage(damage);
        this.damageTask = GlobalVariables.Instance.gameManager.StartCoroutine(this.gettingShotTimer());
    }

    protected override void Despawn()
    {
        base.Despawn();

        if (this.damageTask != null)
        {
            GlobalVariables.Instance.gameManager.StopCoroutine(this.damageTask);
            this.damageTask = null;
        }
    }
}
