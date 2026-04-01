using UnityEngine;
using UnityEngine.UI;
using TMPro;

[SelectionBase] // Verhindert, dass man versehentlich Kinder des Objekts im Editor anklickt
public class Item : MonoBehaviour
{
    [Header("Settings")]
    [Range(0.1f, 5f)] public float holdDuration = 1.0f;

    [Header("State")]
    public bool isEquipped = false;
    public bool isOnGround = true;

    [Header("Visuals")]
    [SerializeField] private Vector3 uiOffset = new Vector3(0, 1.5f, 0);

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
    private Inventory cachedInventory;
    private GameObject canvasObj;
    private Image progressBar;
    private Transform mainCamTransform;

    void Start()
    {
        mainCamTransform = Camera.main.transform;
        if (isOnGround) CreateUIPrompt();
    }

    void Update()
    {
        if (!playerInRange || !isOnGround) return;

        HandleInput();
        UpdateUIOrientation();
    }

    private void UpdateUIOrientation()
    {
        if (this.canvasObj == null) return;
        this.canvasObj.transform.rotation = mainCamTransform.rotation;
    }

    private void HandleInput()
    {
        if (Input.GetButton("Pickup"))
        {
            Timer += Time.deltaTime;
            if (Timer >= holdDuration) Pickup();
        }
        else
        {
            if (Timer > 0) Timer -= Time.deltaTime;
        }
    }

    public void Equip()
    {
        this.Show();
        this.isEquipped = true;
        this.isOnGround = false;
    }

    public void UnEquip()
    {
        this.Hide();
        this.isEquipped = false;
        this.isOnGround = false;
    }

    public void Pickup()
    {
        if (!isOnGround) return;

        isOnGround = false;
        isEquipped = false;

        if (cachedInventory != null)
        {
            cachedInventory.AddItem(this);
        }
        this.Hide();
    }

    public void Drop()
    {
        this.Show(true);
        isOnGround = true;
        isEquipped = false;
        Timer = 0;
    }

    public void Hide()
    // Kann nur auﬂerhalb gecalled werden
    {
        if (this.canvasObj != null) this.canvasObj.SetActive(false);
        this.gameObject.SetActive(false);
    }

    public void Show(bool show_text = false)
    {
    // Show text zeigt denn pickup text
        if (this.canvasObj != null && show_text) this.canvasObj.SetActive(true);
        this.gameObject.SetActive(true);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;

            if (cachedInventory == null)
                cachedInventory = other.GetComponent<Inventory>();

            if (this.canvasObj != null) this.canvasObj.SetActive(isOnGround);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            Timer = 0;
            if (this.canvasObj != null) this.canvasObj.SetActive(false);
        }
    }
    private void CreateUIPrompt()
    {
        this.canvasObj = new GameObject("InteractionUI");
        this.canvasObj.transform.SetParent(this.transform);
        this.canvasObj.transform.localPosition = new Vector3(0, 1.5f, 0);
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
