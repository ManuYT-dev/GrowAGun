using System.Collections;
using TMPro;
using UnityEngine;

public class PlayerStatsHandler : MonoBehaviour
{
    public static Player player;
    public static PlayerStatsHandler Instance;
    
    #region Data
    private float Health = 100;
    private float XP = 0;
    private float Money = 67;
    private float XPPopUps = 0;
    private float XPGained = 0;
    
    private bool start = false;
    private bool ShowingXpBar = false;
    #endregion

    #region UI
    [SerializeField] private GameObject UIPlayerStats;
    [SerializeField] private GameObject XPPrefab;
    [SerializeField] private GameObject XPOverlay;

    [SerializeField] private RectTransform HealthBarBg;
    [SerializeField] private RectTransform HealthBar;
    [SerializeField] private RectTransform XPBarBg;
    [SerializeField] private RectTransform XPBar;

    [SerializeField] private Transform PopUpBox;

    [SerializeField] private GameObject HealthTextObj;
    [SerializeField] private GameObject XPGainedUI;
    [SerializeField] private GameObject XPFraction;    
    [SerializeField] private GameObject MoneyOverlay;
    #endregion

    #region Unity Functions
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        this.start = true;

        if (player == null)
        {
            player = Object.FindFirstObjectByType<Player>();
        }

        this.InitStages(10);

        this.XPPopUps = 0;
        this.XPGained = 0;

        this.Health = player.Health;
        this.XP = player.ASP;
        this.Money = player.Money;

        this.UpdateHP(this.Health);
        this.UpdateXP(this.XP, 0f);
        this.UpdateMoney(this.Money);

        this.start = false;
    }
    #endregion

    #region Inits
    public void InitStages(int stages)
    {
        Player.ASPStages = new()
        {
            { 0, 0 }
        };

        for (int i = 1; i <= stages; i++)
        {
            Player.ASPStages.Add(i, (int)(10f * Mathf.Pow(2f, i))); // exponential calculation code  ASP(stage) =  base * multiplier^stage
        }
    }
    #endregion

    #region UI Updating
    public void UpdateHP(float hp)
    {
        if (!this.start)
        {
            this.Health = hp;
            if (this.HealthBar != null)
            {
                this.HealthBar.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, this.HealthBarBg.sizeDelta.x / 100f * hp);
            }
            
            if (this.HealthTextObj != null)
            {
                this.HealthTextObj.GetComponent<TextMeshProUGUI>().text = $"{this.Health} HP";
            }
        }       
    }

    public void UpdateXP(float xp, float xpgain)
    {
        this.XP = xp;
        this.XPGained += xpgain;

        if (!this.start && GlobalVariables.Instance != null)
        {
            GlobalVariables.Instance.gameManager?.StartCoroutine(this.showXPPopUp(0.5f, xpgain));
        }
    }

    public void UpdateMoney(float money)
    {
        if (!this.start && this.MoneyOverlay != null)
        {
            this.Money = money;
            if (this.MoneyOverlay != null)
            {
                this.MoneyOverlay.GetComponent<TextMeshProUGUI>().text = $"${this.Money}";
            }
        }
    }
    #endregion

    #region Enumerators
    private IEnumerator showXPPopUp(float time = 0.5f, float xpgain = 0)
    {
        Debug.Log("[i] Showing xp pop up");

        if (this.XPPrefab == null)
        {
            yield break;
        }
        
        GameObject xpprefab = GameObject.Instantiate(this.XPPrefab);

        xpprefab.transform.parent = this.PopUpBox;
        xpprefab.transform.localPosition = new(Random.Range(-420f, this.PopUpBox.gameObject.GetComponent<RectTransform>().rect.width-450f),(Random.Range(150f, -this.PopUpBox.gameObject.GetComponent<RectTransform>().rect.height + 230f)), 0f);
        xpprefab.GetComponent<TextMeshProUGUI>().text = $"+{xpgain}";

        this.XPPopUps++;

        float timePassed = 0f;

        while (timePassed < time)
        {
            timePassed += Time.deltaTime;
            xpprefab.transform.localScale = new(1f - (timePassed / time), 1f - (timePassed / time));
            yield return null;
        }
        
        GameObject.Destroy(xpprefab);

        this.XPPopUps--;

        Debug.Log($"{this.XPPopUps}");
        if (this.XPPopUps == 0 && !this.ShowingXpBar)
            GlobalVariables.Instance.gameManager.StartCoroutine(showXPbar());

        Debug.Log("[i] Stoped showing a xp pop up");
    }

    private IEnumerator showXPbar(float time = 2f)
    {
        if (player == null)
        {
            yield break;
        }

        Debug.Log("[i] Showing xp bar");

        this.ShowingXpBar = true;

        this.XPBar.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, this.XPBarBg.sizeDelta.x / Player.ASPStages[player.CurrentASPStage] * this.XP);

        this.XPOverlay.gameObject.SetActive(true);

        Color colorbar = this.XPBar.GetComponent<UnityEngine.UI.Image>().color;
        Color colorbg = this.XPBarBg.GetComponent<UnityEngine.UI.Image>().color;

        colorbar.a = 1f;
        colorbg.a = 1f;

        this.XPBar.GetComponent<UnityEngine.UI.Image>().color = colorbar;
        this.XPBarBg.GetComponent<UnityEngine.UI.Image>().color = colorbg;

        string textRequirement = string.Empty;

        if (player.CurrentASPStage != Player.ASPStages.Count - 1 && player.CurrentASPStage != 0) { textRequirement = $"/{Player.ASPStages[player.CurrentASPStage]}"; }

        this.XPFraction.GetComponent<TextMeshProUGUI>().text = $"{this.XP}{textRequirement}";
        this.XPGainedUI.GetComponent<TextMeshProUGUI>().text = $"+{this.XPGained}";

        this.XPGained = 0;

        float timePassed = 0f;

        while (timePassed < time)
        {
            float alpha = 1f - (timePassed / time);
            colorbar.a = alpha;
            colorbg.a = alpha;

            this.XPBar.GetComponent<UnityEngine.UI.Image>().color = colorbar;
            this.XPBarBg.GetComponent<UnityEngine.UI.Image>().color = colorbg;

            timePassed += Time.deltaTime;

            yield return null;
        }

        colorbar.a = 0f;
        colorbg.a = 0f;

        this.XPBar.GetComponent<UnityEngine.UI.Image>().color = colorbar;
        this.XPBarBg.GetComponent<UnityEngine.UI.Image>().color = colorbg;

        this.XPOverlay.gameObject.SetActive(false);

        this.ShowingXpBar = false;

        Debug.Log("[i] Stoped showing xp bar");
    }
    #endregion
}