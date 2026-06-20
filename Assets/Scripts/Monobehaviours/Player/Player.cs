using TMPro;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using System.Collections;
using UnityEngine.EventSystems;
using System;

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
    public bool inInv { get; private set; } = false;
    private CharacterControlMovement characterControlMovement;
    private bool isShooting = false;

    public GameObject DeathScreen;

    private static float _health = 100f;
    public static float Health { 
        get
        {
            return _health;
        }
        private set
        {
            if (value < 0)
            {
                value = 0;
                
            }
            PlayerStatsHandler.Instance.UpdateHP(value);
            _health = value;           
        }
    }

    private static float _money = 67f;
    public static float Money
    {
        get
        {
            return _money;
        }
        set
        {
            PlayerStatsHandler.Instance.UpdateMoney(value);
            _money = value;
        }
    }

    private static float _asp = 0f;
    public static float ASP
    {
        get => _asp;
        set
        {
            float asp = _asp;
            if (ASPStages.Count != CurrentASPStage + 1)
            {
                if (value >= ASPStages[CurrentASPStage])
                {
                    CurrentASPStage++;
                }
            }
            PlayerStatsHandler.Instance.UpdateXP(value, value - asp);
            _asp = value;
        }
    }

    public static int CurrentASPStage = 0;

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
        this.inventory = this.gameObject.AddComponent<Inventory>();
        this.inventory.Instantiate(10, 30, this.slotPrefab, this.hotbarUIParent, this.mainInvUIParent, this.draggableItemPrefab, true);

        this.characterControlMovement = this.gameObject.AddComponent<CharacterControlMovement>();
        this.characterControlMovement.Instantiate(true);

        this.Eyes.SetActive(false);

        this.InitiateInputs();

        if (StaticLoadData.LoadGame)
            this.PlayerStatsLoad();

        this.gameObject.AddComponent<ItemInteractor>();
        
        Debug.Log("[i] Player initialized");
    }

    private void Start()
    {
        if (GlobalVariables.Instance.InUI)
        {
            MouseLock(false);
        }
    }

    protected void Update()
    {
        if (GlobalVariables.Instance == null || GlobalVariables.Instance.InUI)
            return;

        if (this.isShooting && this.CurrentItem != null && this.CurrentItem.ItemData is Weapon weapon && weapon.chamber != null)
        {
            Vector3 sceenCenter = new(0.5f, 0.5f, 0);
            Ray aimRay = GlobalVariables.Instance.CurrentCamera.ViewportPointToRay(sceenCenter);

            float maxDistance = weapon.chamber.MaxDistance;

            // Gemini start: Select all layers except Player
            int playerLayerID = this.transform.root.gameObject.layer;
            LayerMask maskWithoutPlayer = Physics.AllLayers & ~(1 << playerLayerID);
            // Gemini end

            bool hitSomething = Physics.Raycast(aimRay, out RaycastHit hitInfo, maxDistance,
                maskWithoutPlayer, queryTriggerInteraction: QueryTriggerInteraction.Ignore);

            Vector3 endPoint = hitSomething ? hitInfo.point : aimRay.origin + (aimRay.direction * maxDistance);
            weapon.Shoot(GlobalVariables.Instance.CurrentCamera.transform.position, endPoint);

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
        InputHandler.Items.Primary.started += _ =>
        {
            if (!EventSystem.current.IsPointerOverGameObject() && !GlobalVariables.Instance.InUI)
                this.isShooting = true;
        };
        InputHandler.Items.Primary.canceled += _ => this.isShooting = false;

        // Scoping
        InputHandler.Items.Secondary.started += _ =>
        {
            if (this.CurrentItem != null && this.CurrentItem.ItemData is Weapon weapon && !GlobalVariables.Instance.InUI)
                weapon.ZoomIn();
        };

        InputHandler.Items.Secondary.canceled += _ =>
        {
            if (this.CurrentItem != null && this.CurrentItem.ItemData is Weapon weapon)
                weapon.ZoomOut();
        };

        InputHandler.Player.OpenInv.performed += OpenInv;
    }

    private void OpenInv(InputAction.CallbackContext context)
    {
        HandleInv(true, true);
    }

    private void CloseInv(InputAction.CallbackContext context)
    {
        HandleInv(false, true);
    }

    public void HandleInv(bool open, bool wasOpenedWithKey)
    {
        if(open && GlobalVariables.Instance.InUI && this.inInv)
        {
            Debug.LogWarning("Player Inventory can`t be opened if a UI is opened");
            return;
        }
            

        if (!open && !GlobalVariables.Instance.InUI && !this.inInv)
        {
            Debug.LogWarning("Player Inventory can`t be close if its not opened");
            return;
        }

        if (open && wasOpenedWithKey)
        {
            InputHandler.Player.OpenInv.performed -= OpenInv;
            InputHandler.General.MenuClose.performed += CloseInv;
            Debug.Log("Player Inventory OpenInv removed, CloseInv added");
        }
        else if (!open && wasOpenedWithKey)
        {
            InputHandler.Player.OpenInv.performed += OpenInv;
            InputHandler.General.MenuClose.performed -= CloseInv;
            Debug.Log("Player Inventory OpenInv added, CloseInv removed");
        }

        GlobalVariables.Instance.InUI = open;
        this.inInv = open;

        this.inventory.MainInvUIParent.parent.gameObject.SetActive(open);

        if (open)
            Debug.Log("Player Inventory opened");
        else
            Debug.Log("Player Inventory closed");
    }

    protected override void DestroyEntity()
    {
        Debug.Log("[i] Player Died");
        Time.timeScale = 0f;
        GlobalVariables.Instance.InUI = true;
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

        inventory.UnEquipCurrentIDX();
        Health = 100f;

        Time.timeScale = 1f;
        GlobalVariables.Instance.InUI = false;
    }

    public void PlayerStatsLoad()
    {
        ASP = PlayerPrefs.GetFloat(Enum_PlayerPrefs.ASP.ToString(), 0f);
        Money = PlayerPrefs.GetFloat(Enum_PlayerPrefs.Money.ToString(), 67f);
        Health = PlayerPrefs.GetFloat(Enum_PlayerPrefs.HP.ToString(), 100f);
        CurrentASPStage = PlayerPrefs.GetInt(Enum_PlayerPrefs.CurrentASPStage.ToString(),0);
    }

    public static void PlayerStatsSave()
    {
        PlayerPrefs.SetFloat(Enum_PlayerPrefs.ASP.ToString(), ASP);
        PlayerPrefs.SetFloat(Enum_PlayerPrefs.HP.ToString(), Health);
        PlayerPrefs.SetFloat(Enum_PlayerPrefs.Money.ToString(), Money);
        PlayerPrefs.SetFloat(Enum_PlayerPrefs.CurrentASPStage.ToString(), CurrentASPStage);
    }

    public static void MouseLock(bool y)
    {
        if (y)
        {
            //ChatGPT
            //Prompt: chat wie kann man mouse locken in unity
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            //Ende
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}
