using System.Collections;
using UnityEngine;

public class NPC: Entity
{
    [Header("NPC Values")]
    [SerializeField] private float walkingSpeed;
    [SerializeField] private int currentPathIDX;
    [SerializeField] private Vector3[] walkingPath;

    private bool gettingShot;
    private bool waiting;
    private bool reachedEnd
    {
        get => walkingPath != null && walkingPath.Length - 1 == currentPathIDX;
    }
    private Coroutine currentTask;

    private void Start()
    {
        
    }

    private void Update()
    {
        if (this.waiting)
            return;


    }

    public override void TakeDamage(float damage)
    {
        base.TakeDamage(damage);
        this.currentTask = GlobalVariables.Instance.gameManager.StartCoroutine(this.gettingShotTimer());
    }
    public void Instantiate()
    {

    }

    private void Walk()
    {
        float curSpeed = this.gettingShot ? this.walkingSpeed * 2 : this.walkingSpeed;
    }

    private IEnumerator Wait(float Time = 5f)
    {
        this.waiting = true;
        yield return new WaitForSeconds(Time);
        this.waiting = false;
    }
    
    private IEnumerator gettingShotTimer(float Time = 3f)
    {
        if (this.currentTask != null)
        {
            GlobalVariables.Instance.gameManager.StopCoroutine(this.currentTask);
            this.currentTask = null;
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
