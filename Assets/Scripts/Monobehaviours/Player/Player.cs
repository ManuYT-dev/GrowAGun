using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using Unity.VisualScripting;
using System.Collections.Generic;

public class Player : Entity
{
    [Header("Inventory UI")]
    public GameObject slotPrefab;
    public Transform hotbarUIParent;
    public Transform mainInvUIParent;
    public GameObject draggableItemPrefab;

    [Header("Player Parts")]
    public GameObject Eyes;

    public Inventory inventory;
    private CharacterControlMovement characterControlMovement;
    private bool isShooting = false;

    public GameObject DeathScreen;

    public static float Health 
    { 
        get => PlayerPrefs.GetFloat(Enum_PlayerPrefs.HP.ToString(), 100f);

        set
        {
            PlayerPrefs.SetFloat(Enum_PlayerPrefs.HP.ToString(), value);
            PlayerStatsHandler.Instance.UpdateHP(value);
        }
    }

    public static float Money
    {
        get => PlayerPrefs.GetFloat(Enum_PlayerPrefs.Money.ToString(), 67f);
        set => PlayerPrefs.SetFloat(Enum_PlayerPrefs.Money.ToString(), value);
    }

    public static float ASP
    {
        get => PlayerPrefs.GetFloat(Enum_PlayerPrefs.ASP.ToString(), 0f);
        set
        {
            float asp = ASP;
            if (ASPStages.Count != CurrentASPStage + 1)
            {
                if (value >= ASPStages[CurrentASPStage])
                {
                    CurrentASPStage++;
                }
            }
            PlayerStatsHandler.Instance.UpdateXP(value, value - asp);
            PlayerPrefs.SetFloat(Enum_PlayerPrefs.ASP.ToString(), value);            
        }   
    }

    public static int CurrentASPStage
    {
        get => PlayerPrefs.GetInt(Enum_PlayerPrefs.CurrentASPStage.ToString(), 0);
        set => PlayerPrefs.SetInt(Enum_PlayerPrefs.CurrentASPStage.ToString(), value);
    }

    private static Dictionary<int, int> _aspStages;

    public static Dictionary<int, int> ASPStages
    {
        get
        {
            return _aspStages;
        }
        set
        {
            _aspStages = value;
        }
    }
    

    void Awake()
    {
        Health = 100;

        this.inventory = this.gameObject.AddComponent<Inventory>();
        this.inventory.Instantiate(10, 30, this.slotPrefab, this.hotbarUIParent, this.mainInvUIParent, this.draggableItemPrefab, true);

        this.characterControlMovement = this.gameObject.AddComponent<CharacterControlMovement>();
        this.characterControlMovement.Instantiate(true);

        this.Eyes.SetActive(false);

        this.InitiateInputs();

        this.gameObject.AddComponent<ItemInteractor>();
        Debug.Log("[i] Player initialized");
    }

    protected void Update()
    {
        if (GlobalVariables.Instance == null || GlobalVariables.Instance.InUI)
            return;

        if (this.isShooting && this.CurrentItem != null && this.CurrentItem.ItemData is Weapon weapon)
        {
            Vector3 shootOrigin = GlobalVariables.Instance.CurrentCamera.transform.position;
            Vector3 shootDirection = GlobalVariables.Instance.CurrentCamera.transform.forward;
            weapon.Shoot(shootOrigin, shootDirection);

            if (!weapon.fullAuto)
                this.isShooting = false;
        }

        if (GlobalVariables.Instance.SkateboardUsed)
            this.Eyes.SetActive(true);
        else if (this.Eyes.activeSelf)
            this.Eyes.SetActive(false);
    }

    public override void TakeDamage(float damage)
    {
        Health -= damage;

        if (Health <= 0)
        {
            this.DestroyEntity();
        }
        Debug.Log("[i] Player took damage");   
    }

    private void InitiateInputs()
    {
        InputHandler.Weapons.Reload.performed += _ =>
        {
            if (this.CurrentItem != null && this.CurrentItem.ItemData is Weapon weapon)
            {
                BulletScriptable[] bullets = IDToBullet.GetBulletsByType(weapon.AllowedAmmoType);

                weapon.Reload(30, bullets[0]);
            }
        };

        // Shooting
        InputHandler.Items.Primary.started += _ => this.isShooting = true;
        InputHandler.Items.Primary.canceled += _ => this.isShooting = false;

        // Scoping
        InputHandler.Items.Secondary.started += _ =>
        {
            if (this.CurrentItem != null && this.CurrentItem.ItemData is Weapon weapon)
                weapon.ZoomIn();
        };

        InputHandler.Items.Secondary.canceled += _ =>
        {
            if (this.CurrentItem != null && this.CurrentItem.ItemData is Weapon weapon)
                weapon.ZoomOut();
        };
    }

    protected override void DestroyEntity()
    {
        Debug.Log("[i] Player Died");
        GlobalVariables.Instance.gameManager.StartCoroutine(this.RespawnScreen());
    }

    private IEnumerator RespawnScreen(float time = 3f)
    {
        InputHandler.Player.Jump.performed += Respawn;

        DeathScreen.gameObject.SetActive(true);        

        Transform KeyToRespawn = DeathScreen.transform.Find("Screen").Find("Key");
        TMP_Text text = KeyToRespawn.GetComponent<TMP_Text>();

        string keyboardKey = InputHandler.Player.Jump.GetBindingDisplayString(
        0,
        "Keyboard&Mouse"
        );
        text.text = $"Press {keyboardKey} to Respawn";

        KeyToRespawn.gameObject.SetActive(true);

        Color color = text.color;
        color.a = 0f;
        text.color = color;

        float timePassed = 0f;

        while (timePassed < time)
        {
            timePassed += Time.deltaTime;

            float alpha = 0f + (timePassed / time);
            color.a = alpha;
            text.color = color;

            yield return null;
        }

        color.a = 1f;
        text.color = color;     
    }

    private void Respawn(InputAction.CallbackContext callback)
    {
        this.gameObject.GetComponent<CharacterController>().enabled = false;
        this.gameObject.transform.position = GlobalVariables.Instance.Spawnpoints[GlobalVariables.Instance.CurrentSpawnIDX];
        this.gameObject.GetComponent<CharacterController>().enabled = true;
        DeathScreen.gameObject.SetActive(false);
        InputHandler.Player.Jump.performed -= Respawn;
    }

    public static void StatsReset()
    {
        ASP = 0f;
        Money = 67f;
        Health = 100f;
        CurrentASPStage = 0;
    }
}
