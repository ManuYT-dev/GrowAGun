using UnityEngine;
using UnityEngine.InputSystem;

public class SeedFlag : Interactable
{
    [SerializeReference] private GroundSeed groundSeed;
    [SerializeReference] private GameObject seedPrefab;
    private bool initialized;

    public void Initialize(GroundSeed seed)
    {
        this.groundSeed = seed;
        this.initialized = true;
    }

    protected virtual void Awake()
    {
        this.Hide();
    }

    public override void Start()
    {
        base.Start();
        if (!this.initialized)
            throw new System.Exception("SeedFlag wasn´t initialized");

        string keyboardKey = InputHandler.Items.Interact.GetBindingDisplayString(
        0,
        "Keyboard&Mouse"
        );
        this.InteractionText = $"{keyboardKey} to pickup";
    }

    protected override void Interact(Entity interactingEntity)
    {
        if (interactingEntity.gameObject.TryGetComponent(out Inventory inventory))
        {
            GameObject seed = Instantiate(this.seedPrefab);
            seed.transform.position = this.transform.position;
        }
        else
            Debug.LogWarning("Interacting Entity has no inventory");
        this.groundSeed.FlagUp = false;
        this.Hide();
    }

    public void UpdatePosition(Vector3 position)
    {
        this.transform.position = position + new Vector3 (0f, 0.3f, 0f);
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