using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Interactable : BaseBehaviour
{
    [Header("Interaction Settings")]
    [SerializeField] protected float textHeightOffset = 1f;  // how high over the center of the object the text should be 
    [SerializeField] public float defaultInteractionSize = 2f;
    [SerializeReference] protected Collider OptionalCollider;

    private GameObject canvasObj;
    private string _interactiontext;
    protected string InteractionText
    {
        get
        {
            return _interactiontext;
        }
        set
        {
            _interactiontext = value;
            this.CreateUIPrompt();
        }
    }

    [SerializeField] private bool ToggleInteraction = false;
    private Entity interactor;

    #region Init
    public virtual void Start()
    // Wenn man bei einer anderen classe Start benutzen will muss man das machen:
    // protected override void Start()
    // {
    //      this.InteractionText = "dein label text";
    //      "der code in deiner start"
    // }
    {
        this.InteractionText = "Default"; // Default text
        int interactableLayer = LayerMask.NameToLayer("Interactable");

        if (LayerMask.NameToLayer("HeldItem") == this.gameObject.layer)
        {
            interactableLayer = this.gameObject.layer;
        }

        foreach (Transform childTransform in this.GetComponentsInChildren<Transform>(true))
        {
            childTransform.gameObject.layer = interactableLayer;
        }

        if (this.OptionalCollider == null)
        {
            this.OptionalCollider = this.gameObject.GetComponent<Collider>();
            if (this.OptionalCollider == null)
            {
                SphereCollider newSphere = this.gameObject.AddComponent<SphereCollider>();

                newSphere.radius = this.defaultInteractionSize;
                newSphere.center = Vector3.zero;
                newSphere.isTrigger = true;

                this.OptionalCollider = newSphere;
            }
        }

        InputHandler.Items.Interact.started += this.HandleInput;
        Debug.Log("[i] Interactable initialized");
    }

    protected virtual void Update()
    {
    // Wenn man bei einer anderen classe Update benutzen will muss man das machen:
    // protected override void Update()
    // {
    //      base.Update();
    //      "der code in deiner update"
    // }
        if (!this.ToggleInteraction)
            return;

        this.UpdateUIOrientation();
    }
    protected virtual void Interact(Entity interactingEntity)
    {
        throw new System.Exception("Implement your own interaction for the object");
    }

    protected virtual void OnDestroy()
    {
        if (this.canvasObj != null)
            Destroy(this.canvasObj);
        InputHandler.Items.Interact.started -= this.HandleInput;
    }
    #endregion

    #region Public
    public virtual void ShowText(Entity interactor)
    {
        this.ToggleInteraction = true;
        if (this.canvasObj != null)
        {
            this.canvasObj.SetActive(true);
        }
        this.interactor = interactor;
        Debug.Log("[i] WorldItem text shown");
    }

    public void HideText()
    {
        this.ToggleInteraction = false;
        if (this.canvasObj != null)
        {
            this.canvasObj.SetActive(false);
        }
        this.interactor = null;
        Debug.Log("[i] WorldItem text hidden");
    }
    #endregion

    #region Private
    private void UpdateUIOrientation()
    {
        if (this.canvasObj == null)
            return;

        float temp_heightOffset = this.textHeightOffset;

        this.canvasObj.transform.SetPositionAndRotation(
            position: this.OptionalCollider.bounds.center + (Vector3.up * temp_heightOffset),
            rotation: GlobalVariables.Instance.CurrentCamera.transform.rotation
            );
    }

    private void HandleInput(InputAction.CallbackContext _)
    {
        if (this.ToggleInteraction && this.interactor != null && this.isActiveAndEnabled)
        {
            Debug.Log("[i] Interacting");
            this.Interact(this.interactor);
        }
    }

    // Gemini prompt: How can i create ui in my code
    private void CreateUIPrompt()
    {
        if (this.canvasObj != null)
        {
            DestroyImmediate(this.canvasObj);
        }

        this.canvasObj = new GameObject("InteractionUI_" + gameObject.name);
        this.canvasObj.transform.SetParent(null);        

        Canvas canvas = this.canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        this.canvasObj.transform.localScale = new Vector3(0.01f, 0.01f, 0.01f);

        GameObject textObj = new GameObject("PromptText");
        textObj.transform.SetParent(this.canvasObj.transform, false);
        textObj.layer = LayerMask.NameToLayer("Interaction Text");

        TextMeshProUGUI text = textObj.AddComponent<TextMeshProUGUI>();

        TMP_FontAsset overlayFont = Resources.Load<TMP_FontAsset>("Fonts & Materials/UIOnTop");
        Material overlayMat = Resources.Load<Material>("Fonts & Materials/UIOnTop");

        if (overlayFont != null && overlayMat != null)
        {
            text.font = overlayFont;               
            text.fontSharedMaterial = overlayMat;
            text.fontSharedMaterial.SetTexture(ShaderUtilities.ID_MainTex, overlayFont.atlasTexture);
        }
        else
        {
            Debug.LogWarning("UIOnTop assets not found in Resources/Fonts & Materials/!");
        }

        text.text = this.InteractionText;
        text.fontSize = 20;
        text.alignment = TextAlignmentOptions.Center;
        
        this.canvasObj.layer = LayerMask.NameToLayer("Interaction Text");
        foreach (Transform childTransform in this.canvasObj.GetComponentsInChildren<Transform>(true))
        {
            childTransform.gameObject.layer = this.canvasObj.layer;
        }

        this.canvasObj.SetActive(false);
        Debug.Log("[i] UI created");
    }
#endregion
}
