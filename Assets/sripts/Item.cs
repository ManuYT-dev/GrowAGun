using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Item : MonoBehaviour
{
    public float holdDuration = 1.0f;
    [SerializeField] bool equiped = false;

    private float _timer;
    private float timer
    {
        get => _timer;
        set
        {
            _timer = Mathf.Clamp(value, 0, this.holdDuration);

            if (this.progressBar != null)
            {
                this.progressBar.fillAmount = _timer / this.holdDuration;
            }
        }
    }
    private bool playerInRange = false;

    private GameObject canvasObj;
    private Image progressBar;

    void Start()
    {
        CreateUIPrompt();
    }
    void Update()
    {
        if (this.playerInRange && !this.IsEquiped())
        {
            HandleInput();
            Transform cam = Camera.main.transform;
            this.canvasObj.transform.LookAt(cam);
            this.canvasObj.transform.Rotate(0, 180, 0);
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

    public bool IsEquiped()
    {
        return this.equiped;
    }

    public void Equip()
    {
        this.equiped = true;
    }

    public void UnEquip()
    {
        this.equiped = false;
    }

    private void HandleInput()
    {
        if (Input.GetButton("Pickup"))
        {
            this.timer += Time.deltaTime;
            if (this.timer >= this.holdDuration)
            {
                Equip();
            }
        }
        else
        {
            if (timer != 0f)
            {
                this.timer -= Time.deltaTime;
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            this.playerInRange = true;
            this.canvasObj.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            this.playerInRange = false;
            this.canvasObj.SetActive(false);
            this.timer = 0f;
        }
    }
}
