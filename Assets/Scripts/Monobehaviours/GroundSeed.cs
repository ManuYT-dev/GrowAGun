using System;
using System.Linq;
using System.Threading;
using System.Collections;
using UnityEngine;

public class GroundSeed : MonoBehaviour
{
    public float defaultInteractionSize { get; private set; } = 2;
    public Vector3 Position { get; private set; }
    public GameObject seedFlagPrefab;
    [SerializeReference] private SeedFlag seedFlag;
    private bool positionChanging = false;
    private bool _flagUp = false;
    public bool FlagUp
    {
        get { return _flagUp; }
        set
        {
            _flagUp = value;

            if (value)
            {
                this.Hide();
                this.seedFlag.Show();
            }
            else
            {
                this.Show();
                this.seedFlag.Hide();
            }

            if (!value && !this.positionChanging)
                GlobalVariables.Instance.gameManager.StartCoroutine(this.changePosition(3f));
        }
    }

    private void Awake()
    {
        this.seedFlagPrefab = Instantiate(seedFlagPrefab);
        this.seedFlag = seedFlagPrefab.GetComponent<SeedFlag>();
        this.seedFlag.Initialize(this);
    }

    void Start()
    {
        GlobalVariables.Instance.GroundSeeds.Add(this);
        SphereCollider? collider = this.gameObject.GetComponents<SphereCollider>()?.FirstOrDefault();
        if (collider == null)
        {
            collider = this.gameObject.AddComponent<SphereCollider>();
            collider.isTrigger = true;
            collider.radius = this.defaultInteractionSize;
            collider.center = Vector3.zero;
        }

        this.changePosition();
        Debug.Log("[i] GroundSeed initialized");
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("[i] Object went into range");
        if (other.gameObject.TryGetComponent(out Player _))
        {
            this.putFlagUp();
            this.gameObject.SetActive(false);
        }
    }

    private void putFlagUp()
    {
        Debug.Log("Flag put up");
        this.FlagUp = true;
        this.seedFlag.UpdatePosition(this.transform.position);
        this.seedFlag.Show();
    }

    private void changePosition()
    {
        this.positionChanging = true;
        this.gameObject.SetActive(true);

        // Später wenn wir spawn Areas haben hier die respawn funktion hinzufügen

        Debug.Log("[i] Ground seed position changed");
        this.positionChanging = false;
    }

    // https://docs.unity3d.com/ScriptReference/Coroutine.html
    private IEnumerator changePosition(float waitTime)
    {
        this.positionChanging = true;
        yield return new WaitForSeconds(waitTime);
        this.changePosition();
    }

    public void Hide()
    {
        this.gameObject.SetActive(false);
    }

    public void Show()
    {
        this.gameObject.SetActive(true);
    }
}
