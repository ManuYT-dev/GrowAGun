using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class NPC: Entity
{
    [Header("NPC Values")]
    [SerializeField] private float walkingSpeed = 10f;
    [SerializeField] private int currentPathIDX = 0;
    [SerializeField] private List<Vector3> walkingPath;

    private bool gettingShot;
    private bool waiting;
    private bool reachedEnd
    {
        get => walkingPath != null && walkingPath.Count - 1 == currentPathIDX;
    }

    private Coroutine damageTask;
    private Coroutine waitingTask;

    private CharacterController controller;

    private void Start()
    {
        if (!this.TryGetComponent(out this.controller))
        {
            this.controller = this.AddComponent<CharacterController>();
        }
        this.walkingPath = walkingPath != null ? this.walkingPath : new();
    }

    private void Update()
    {
        if (this.waiting)
            return;
        this.Walk();
    }

    public override void TakeDamage(float damage)
    {
        base.TakeDamage(damage);
        this.damageTask = GlobalVariables.Instance.gameManager.StartCoroutine(this.gettingShotTimer());
    }

    public void Instantiate()
    {

    }

    private void Walk()
    {
        float curSpeed = this.gettingShot ? this.walkingSpeed * 2 : this.walkingSpeed;
        Vector3 target = this.walkingPath[this.currentPathIDX];
        Vector3 direction = target - this.transform.position;
        this.ReachedCheckpoint();
    }

    private void ReachedCheckpoint()
    {
        this.currentPathIDX++;
        if (this.reachedEnd)
        {
            this.Despawn();
        }

        if (this.gettingShot)
            return;

        this.waitingTask = GlobalVariables.Instance.gameManager.StartCoroutine(this.Wait());
    }

    private IEnumerator Wait(float Time = 5f)
    {
        this.waiting = true;
        yield return new WaitForSeconds(Time);
        this.waiting = false;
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

        this.waiting = false;
        this.gettingShot = true;
        yield return new WaitForSeconds(Time);
        this.gettingShot = false;
    }

    private void Despawn()
    {
        Destroy(this.gameObject);
    }
}
