using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static System.Net.Mime.MediaTypeNames;

public class PlayerStatsHandler : MonoBehaviour
{
    public static PlayerStatsHandler Instance;

    #region Data
    private float health = 100;
    private float xp = 0;
    private float money = 67;
    private float xpPopUps = 0;
    private float xpGained = 0;

    private bool start = false;
    private bool showingXpBar = false;
    #endregion

    #region UI
    [SerializeField] private GameObject UIPlayerStats;
    [SerializeField] private GameObject xpPrefab;
    [SerializeField] private GameObject xpOverlay;

    [SerializeField] private RectTransform healthbarBg;
    [SerializeField] private RectTransform healthbar;
    [SerializeField] private RectTransform xpBarBg;
    [SerializeField] private RectTransform xpBar;

    [SerializeField] private Transform popUpBox;

    [SerializeField] private GameObject hpTextObj;
    [SerializeField] private GameObject xpGainedUI;
    [SerializeField] private GameObject xpFraction;    
    [SerializeField] private GameObject moneyOverlay;
    #endregion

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
        start = true;

        InitStages(10);

        xpPopUps = 0;
        xpGained = 0;

        this.health = Player.Health;
        this.xp = Player.ASP;
        this.money = Player.Money;

        UpdateHP(this.health);
        UpdateXP(this.xp, 0f);
        UpdateMoney(this.money);

        start = false;
    }
    public void UpdateHP(float hp)
    {
        if (!start)
        {
            this.health = hp;
            healthbar.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, healthbarBg.sizeDelta.x / 100f * hp);
            hpTextObj.GetComponent<TextMeshProUGUI>().text = $"{this.health} HP";
        }       
    }

    public void UpdateXP(float xp, float xpgain)
    {
        this.xp = xp;
        xpGained += xpgain;

        if (!start)
            GlobalVariables.Instance.gameManager.StartCoroutine(showXPPopUp(0.5f, xpgain));
    }

    public void UpdateMoney(float money)
    {
        if (!start)
        {
            this.money = money;
            this.moneyOverlay.GetComponent<TextMeshProUGUI>().text = $"${this.money}";
        }
    }

    private IEnumerator showXPPopUp(float time = 0.5f, float xpgain = 0)
    {
        Debug.Log("[i] Showing xp pop up");
        
        GameObject xpprefab = GameObject.Instantiate(xpPrefab);

        xpprefab.transform.parent = popUpBox;
        xpprefab.transform.localPosition = new(Random.Range(-420f, popUpBox.gameObject.GetComponent<RectTransform>().rect.width-450f),(Random.Range(150f, -popUpBox.gameObject.GetComponent<RectTransform>().rect.height + 230f)), 0f);
        xpprefab.GetComponent<TextMeshProUGUI>().text = $"+{xpgain}";

        xpPopUps++;

        float timePassed = 0f;

        while (timePassed < time)
        {
            timePassed += Time.deltaTime;
            xpprefab.transform.localScale = new(1f - (timePassed / time), 1f - (timePassed / time));
            yield return null;
        }
        
        GameObject.Destroy(xpprefab);

        xpPopUps--;

        Debug.Log($"{xpPopUps}");
        if (xpPopUps == 0 && !showingXpBar)
            GlobalVariables.Instance.gameManager.StartCoroutine(showXPbar());

        Debug.Log("[i] Stoped showing a xp pop up");
    }

    private IEnumerator showXPbar(float time = 2f)
    {
        Debug.Log("[i] Showing xp bar");

        showingXpBar = true;

        xpBar.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, xpBarBg.sizeDelta.x / Player.ASPStages[Player.CurrentASPStage] * xp);

        xpOverlay.gameObject.SetActive(true);

        UnityEngine.Color colorbar = xpBar.GetComponent<UnityEngine.UI.Image>().color;
        UnityEngine.Color colorbg = xpBarBg.GetComponent<UnityEngine.UI.Image>().color;

        colorbar.a = 1f;
        colorbg.a = 1f;

        xpBar.GetComponent<UnityEngine.UI.Image>().color = colorbar;
        xpBarBg.GetComponent<UnityEngine.UI.Image>().color = colorbg;

        string textRequirement = string.Empty;

        if (Player.CurrentASPStage != Player.ASPStages.Count - 1 && Player.CurrentASPStage != 0) { textRequirement = $"/{Player.ASPStages[Player.CurrentASPStage]}"; }

        xpFraction.GetComponent<TextMeshProUGUI>().text = $"{xp}{textRequirement}";
        xpGainedUI.GetComponent<TextMeshProUGUI>().text = $"+{xpGained}";

        xpGained = 0;

        float timePassed = 0f;

        while (timePassed < time)
        {
            float alpha = 1f - (timePassed / time);
            colorbar.a = alpha;
            colorbg.a = alpha;

            xpBar.GetComponent<UnityEngine.UI.Image>().color = colorbar;
            xpBarBg.GetComponent<UnityEngine.UI.Image>().color = colorbg;

            timePassed += Time.deltaTime;

            yield return null;
        }

        colorbar.a = 0f;
        colorbg.a = 0f;

        xpBar.GetComponent<UnityEngine.UI.Image>().color = colorbar;
        xpBarBg.GetComponent<UnityEngine.UI.Image>().color = colorbg;

        xpOverlay.gameObject.SetActive(false);

        showingXpBar = false;

        Debug.Log("[i] Stoped showing xp bar");
    }

    public void InitStages(int stages)
    {
        Player.ASPStages = new Dictionary<int, int>();

        Player.ASPStages.Add(0, 0);

        for (int i = 1; i <= stages; i++)
        {
            Player.ASPStages.Add(i, (int)(10f * Mathf.Pow(2f, i))); // exponential calculation code  ASP(stage) =  base * multiplier^stage
        }
    }    
}