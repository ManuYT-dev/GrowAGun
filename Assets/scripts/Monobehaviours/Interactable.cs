using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Interactable : MonoBehaviour
{
    [Header("Interaction Settings")]
    [SerializeField] protected float textHeightOffset = 1f;  // how high over the center of the object the text should be 
    [SerializeField] public float defaultInteractionSize = 0.5f;

    private GameObject canvasObj;
    private Image progressBar;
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


    protected virtual void Start()
    // Wenn man bei einer anderen classe Start benutzen will muss man das machen:
    // protected override void Start()
    // {
    //      this.InteractionText = "dein label text";
    //      "der code in deiner start"
    // }
    {
        this.InteractionText = "Default"; // Default text
        this.gameObject.layer = LayerMask.NameToLayer("Interactable");

        SphereCollider? collider = this.gameObject.GetComponents<SphereCollider>()?.FirstOrDefault();
        if (collider == null)
        {
            collider = this.gameObject.AddComponent<SphereCollider>();
            collider.isTrigger = true;
            collider.radius = this.defaultInteractionSize;
            collider.center = Vector3.zero;
        }

        InputHandler.Player.Interact.started += this.HandleInput;
    }

    protected virtual void Update()
    {
    // Wenn man bei einer anderen classe Update benutzen will muss man das machen:
    // protected override void Update()
    // {
    //      base.Update();
    //      "der code in deiner update"
    // }
        if (!this.ToggleInteraction) return;

        this.UpdateUIOrientation();
    }
    protected virtual void Interact(Entity interactingEntity)
    {
        throw new System.Exception("Implement your own interaction for the object");
    }

    public virtual void ShowText(Entity interactor)
    {
        this.ToggleInteraction = true;
        if (this.canvasObj != null)
        {
            this.canvasObj.SetActive(true);
        }
        this.interactor = interactor;
    }

    public void HideText()
    {
        this.ToggleInteraction = false;
        if (this.canvasObj != null)
        {
            this.canvasObj.SetActive(false);
        }
        this.interactor = null;
    }

    private void UpdateUIOrientation()
    {
        if (this.canvasObj == null) return;

        float temp_heightOffset = this.textHeightOffset;

        this.canvasObj.transform.SetPositionAndRotation(
            position: this.transform.position + (Vector3.up * temp_heightOffset),
            rotation: GlobalVariables.Instance.CurrentCamera.transform.rotation
            );
    }

    private void HandleInput(InputAction.CallbackContext _)
    {
        if (this.ToggleInteraction && this.interactor != null)
        {
            this.Interact(this.interactor);
        }
    }

    private void OnDestroy()
    {
        if (this.canvasObj != null) Destroy(this.canvasObj);
    }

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

        Sprite whiteSprite = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 4, 4), Vector2.one * 0.5f);

        GameObject bgObj = new GameObject("BarBackground");
        bgObj.transform.SetParent(this.canvasObj.transform, false);
        RectTransform bgRect = bgObj.AddComponent<RectTransform>();
        bgRect.sizeDelta = new Vector2(100, 10);
        bgRect.anchoredPosition = new Vector3(0, -20, 0);

        Image bgImage = bgObj.AddComponent<Image>();
        bgImage.sprite = whiteSprite;
        bgImage.color = new Color(0, 0, 0, 0.5f);

        if (overlayMat != null) bgImage.material = overlayMat;

        GameObject fillObj = new GameObject("BarFill");
        fillObj.transform.SetParent(bgObj.transform, false);
        RectTransform fillRect = fillObj.AddComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.sizeDelta = Vector2.zero;

        this.progressBar = fillObj.AddComponent<Image>();
        this.progressBar.sprite = whiteSprite;
        this.progressBar.color = Color.green;
        this.progressBar.type = Image.Type.Filled;
        this.progressBar.fillMethod = Image.FillMethod.Horizontal;
        this.progressBar.fillAmount = 0f;
        if (overlayMat != null) this.progressBar.material = overlayMat;

        this.canvasObj.SetActive(false);
    }
}
