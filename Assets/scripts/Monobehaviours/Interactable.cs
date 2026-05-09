using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Interactable : MonoBehaviour
{
    [Header("Interaction Settings")]
    [SerializeField] public float defaultInteractionSize = 2.5f;
    [Range(0.1f, 5f)][SerializeField] protected float holdDuration = 1.0f;
    [SerializeField] protected float textHeightOffset = 1f;  // how high over the center of the object the text should be 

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

    private float _timer;
    private float Timer
    {
        get => _timer;
        set
        {
            _timer = Mathf.Clamp(value, 0, holdDuration);
            if (progressBar != null)
                progressBar.fillAmount = _timer / holdDuration;
        }
    }

    private bool playerInRange;
    private bool ToggleInteraction = true;
    private Entity player;


    protected virtual void Start()
    // Wenn man bei einer anderen classe Start benutzen will muss man das machen:
    // protected override void Start()
    // {
    //      this.InteractionText = "dein label text";
    //      "der code in deiner start"
    // }
    {
        this.InteractionText = "Default"; // Default text

        SphereCollider? collider = this.gameObject.GetComponents<SphereCollider>()?.Where(component => component.isTrigger == true).FirstOrDefault();
        Debug.Log("asd");
        if (collider == null)
        {
            collider = this.gameObject.AddComponent<SphereCollider>();
            collider.isTrigger = true;
            collider.radius = this.defaultInteractionSize;
            collider.center = Vector3.zero;
        }
    }

    protected virtual void Update()
    {
    // Wenn man bei einer anderen classe Update benutzen will muss man das machen:
    // protected override void Update()
    // {
    //      base.Update();
    //      "der code in deiner update"
    // }
        if (!playerInRange) return;

        this.HandleInput();
        this.UpdateUIOrientation();
    }
    protected virtual void Interact(Entity interacting_entity)
    {
        throw new System.Exception("Implement your own interaction for the object");
    }

    protected void ShowText()
    {
        this.ToggleInteraction = true;
        if (this.playerInRange && this.canvasObj != null)
        {
            this.canvasObj.SetActive(true);
        }
    }

    protected void HideText()
    {
        this.ToggleInteraction = false;
        if (this.canvasObj != null)
        {
            this.canvasObj.SetActive(false);
        }
    }

    private void UpdateUIOrientation()
    {
        if (this.canvasObj == null) return;

        float temp_heightOffset = this.textHeightOffset;

        this.canvasObj.transform.SetPositionAndRotation(
            position: this.transform.position + (Vector3.up * temp_heightOffset),
            rotation: GlobalVariables.CurrentCamera.transform.rotation
            );
    }

    private void HandleInput()
    {
        if (InputHandler.Player.Interact.IsPressed())
        {
            this.Timer += Time.deltaTime;
            if (this.Timer >= holdDuration)
            {
                this.Interact(this.player);
                this.Timer = 0;
            }
        }
        else
        {
            if (this.Timer > 0) this.Timer -= Time.deltaTime;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            this.playerInRange = true;
            this.player = other.GetComponent<Entity>();

            if (this.ToggleInteraction && this.canvasObj != null) this.canvasObj.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && this.ToggleInteraction)
        {
            this.Timer = 0;
            playerInRange = false;
            this.player = null;

            if (this.canvasObj != null) this.canvasObj.SetActive(false);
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
