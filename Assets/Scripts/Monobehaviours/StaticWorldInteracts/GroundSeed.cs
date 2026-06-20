using System.Linq;
using System.Collections;
using UnityEngine;

public class GroundSeed : BaseBehaviour
{
    public GameObject seedFlagPrefab;
    public int spawnarea = 0;

    [SerializeReference] private SeedFlag seedFlag;

    private bool positionChanging = false;
    private bool _flagUp = false;

    public float defaultInteractionSize { get; private set; } = 2;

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

            if (!value && !this.positionChanging)
                GlobalVariables.Instance.gameManager.StartCoroutine(this.changePosition(150f));
        }
    }
    private Player player;

    private void Awake()
    {
        this.seedFlagPrefab = Instantiate(seedFlagPrefab);
        this.seedFlag = seedFlagPrefab.GetComponent<SeedFlag>();
        this.seedFlag.Initialize(this);
    }

    private void Start()
    {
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

    private void Update()
    {
        if (this.player != null && this.player.CurrentItem != null && this.player.CurrentItem.ItemData is SeedDetektor)
        {
            this.putFlagUp();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("[i] Object went into range");
        if (other.gameObject.TryGetComponent(out this.player) && this.player.CurrentItem != null && this.player.CurrentItem.ItemData is SeedDetektor)
        {
            this.putFlagUp();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        this.player = null;
    }

    private void putFlagUp()
    {
        Debug.Log("Flag put up");

        this.seedFlag.UpdatePosition(this.transform.position);
        this.FlagUp = true;
        this.player = null;
    }

    private void changePosition()
    {
        this.positionChanging = true;

        this.seedFlag.Hide();
        this.Show();

        this.transform.position = Groundseed_handler.Instance.GetRandomPosition(this.spawnarea);

        Debug.Log("[i] Ground seed position changed");
        this.positionChanging = false;
    }

    // https://docs.unity3d.com/ScriptReference/Coroutine.html
    private IEnumerator changePosition(float waitTime)
    {
        this.positionChanging = true;
        this.seedFlag.Hide();
        yield return new WaitForSeconds(waitTime);
        this.changePosition();
    }

    public void Hide()
    {
        this.gameObject.SetActive(false);
        GlobalVariables.Instance.GroundSeeds.Remove(this);
    }

    public void Show()
    {
        this.gameObject.SetActive(true);
        GlobalVariables.Instance.GroundSeeds.Add(this);
    }
}
