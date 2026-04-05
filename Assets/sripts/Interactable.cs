using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Interactable : MonoBehaviour
{
    [Header("Interaction Settings")]
    [Range(0.1f, 5f)] public float holdDuration = 1.0f;

    private GameObject canvasObj;
    private Image progressBar;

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
    private bool active = true;
    private Entity player;

    protected virtual void Start()
    {
        this.CreateUIPrompt();
    }

    protected virtual void Update()
    {
        if (!playerInRange) return;

        this.HandleInput();
        this.UpdateUIOrientation();
    }

    public void ShowText()
    {
        this.active = true;
        if (this.playerInRange && this.canvasObj != null)
        {
            this.canvasObj.SetActive(true);
        }
    }

    public void HideText()
    {
        this.active = false;
        if (this.canvasObj != null)
        {
            this.canvasObj.SetActive(false);
        }
    }

    private void UpdateUIOrientation()
    {
        if (this.canvasObj == null) return;
        this.canvasObj.transform.rotation = Camera.main.transform.rotation;
    }

    public virtual void Interact(Entity interacting_entity)
    {
        throw new System.Exception("Implement your own interaction for the object");
    }

    private void HandleInput()
    {
        if (Input.GetButton("Pickup"))
        {
            this.Timer += Time.deltaTime;
            if (this.Timer >= holdDuration) Interact(this.player);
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

            if (this.active && this.canvasObj != null) this.canvasObj.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && this.active)
        {
            this.Timer = 0;
            playerInRange = false;
            this.player = null;

            if (this.canvasObj != null) this.canvasObj.SetActive(false);
        }
    }

    private void CreateUIPrompt()
    {
        this.canvasObj = new GameObject("InteractionUI");
        this.canvasObj.transform.SetParent(this.transform);
        this.canvasObj.transform.localPosition = new Vector3(0, 0.5f, 0);
        Canvas canvas = this.canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        this.canvasObj.transform.localScale = new Vector3(0.01f, 0.01f, 0.01f);

        GameObject textObj = new GameObject("PromptText");
        textObj.transform.SetParent(this.canvasObj.transform, false);
        TextMeshProUGUI text = textObj.AddComponent<TextMeshProUGUI>();
        text.text = "Halte [E] zum Aufheben";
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

        this.canvasObj.SetActive(false);
    }
}
