using TMPro;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using System.Collections;
using UnityEngine.EventSystems;
using Newtonsoft.Json;
using System.Xml.Serialization;

public class Player : Entity
{
    #region Variables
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
    #endregion

    #region Properties
    [JsonIgnore] public override float Health { 
        get
        {
            return this._health;
        }
        protected set
        {
            if (value < 0)
            {
                value = 0;
            }

            if (PlayerStatsHandler.Instance != null)
            {
                PlayerStatsHandler.Instance?.UpdateHP(value);
            }
            this._health = value;           
        }
    }

    private float _money = 67f;
    public float Money
    {
        get
        {
            return _money;
        }
        set
        {
            if (PlayerStatsHandler.Instance != null)
            {
                PlayerStatsHandler.Instance.UpdateMoney(value);
            }
            _money = value;
        }
    }

    public int CurrentASPStage = 0;
    private float _asp = 0f;
    public float ASP
    {
        get => _asp;
        set
        {
            if (ASPStages != null && ASPStages.Count != CurrentASPStage + 1)
            {
                if (value >= ASPStages[CurrentASPStage])
                {
                    CurrentASPStage++;
                }
            }
            if (PlayerStatsHandler.Instance != null)
            {
                PlayerStatsHandler.Instance?.UpdateXP(value, value - ASP);
            }
            _asp = value;
        }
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
    #endregion

    #region Unity Functions
    private void Awake()
    {        
        this.inventory = this.gameObject.AddComponent<Inventory>();
        this.inventory.Instantiate(10, 36, this.slotPrefab, this.hotbarUIParent, this.mainInvUIParent, this.draggableItemPrefab, true);

        this.characterControlMovement = this.gameObject.AddComponent<CharacterControlMovement>();
        this.characterControlMovement.Instantiate(true);

        this.Eyes.SetActive(false);

        this.SubscribeInputs();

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

        if (this.isShooting && this.CurrentItem != null && this.CurrentItem.ItemData is Weapon weapon)
        {
            weapon.LoadChamber();

            if (weapon.chamber == null)
            {
                weapon.PlayMagEmptySound(); // Force shoot with no ammo in chamber so the sound for emptymag plays

                if (!weapon.fullAuto)
                    this.isShooting = false;

                return;
            }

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

    protected override void OnDestroy()
    {
        base.OnDestroy();

        this.UnsubscribeInputs();
    }
    #endregion

    #region Overrides
    public override void TakeDamage(float damage)
    {
        Health -= damage;

        if (Health <= 0)
        {
            this.DestroyEntity();
        }
        Debug.Log("[i] Player took damage");   
    }

    protected override void DestroyEntity()
    {
        Debug.Log("[i] Player Died");
        Time.timeScale = 0f;
        GlobalVariables.Instance.InUI = true;
        GlobalVariables.Instance.gameManager.StartCoroutine(this.RespawnScreen());
    }

    public override void Load(EntitySerialize entitySerialize)
    {
        base.Load(entitySerialize);

        if (entitySerialize is PlayerSerialize playerSerialize)
        {
            this.CurrentASPStage = playerSerialize.CurrentASPStage;
            this.Money = playerSerialize.Money;
            this.ASP = playerSerialize.ASP;
        }
        else
        {
            Debug.LogWarning("[w] Trying to load a player without a PlayerSerialize");
        }
    }

    public void HandleInv(bool open, bool wasOpenedWithKey)
    {
        if (open && GlobalVariables.Instance.InUI && this.inInv)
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
    #endregion

    #region Inputs
    private void OpenInv(InputAction.CallbackContext context)
    {
        if (!GlobalVariables.Instance.InPauseMenu)
        {
            this.HandleInv(true, true);
            AmmoSidebarManager.Instance?.RefreshAmmoSidebar();
        }        
    }

    private void CloseInv(InputAction.CallbackContext context)
    {
        WeaponInfoPanel.Instance?.HideInfo();
        this.HandleInv(false, true);
    }

    private void Reload(InputAction.CallbackContext callbackContext)
    {
        if (!callbackContext.performed)
            return;

        if (this.CurrentItem != null && this.CurrentItem.ItemData is Weapon weapon)
        {
            if (GlobalVariables.Instance.AmmoReserves.TryGetValue(weapon.AllowedAmmoType, out AmmoStack[] allowedBullets))
            {
                int selectedSlot = GlobalVariables.Instance.SelectedAmmoIndices[weapon.AllowedAmmoType];
                AmmoStack ammoStack = allowedBullets[selectedSlot];

                if (ammoStack.Bullets <= 0)
                {
                    int idx = 0;
                    foreach (AmmoStack stack in allowedBullets)
                    {
                        if (0 < stack.Bullets)
                        {
                            ammoStack = stack;
                            GlobalVariables.Instance.SelectedAmmoIndices[weapon.AllowedAmmoType] = idx;

                            selectedSlot = idx;
                            break;
                        }
                        idx++;
                    }
                }

                if (ammoStack.Bullets > 0)
                {
                    int leftoverAmmo = weapon.Reload(ammoStack.Bullets, ammoStack.bulletScriptable);
                    allowedBullets[selectedSlot] = new(leftoverAmmo, ammoStack.bulletID);
                }
            }
        }
    }

    private void Primary(InputAction.CallbackContext callbackContext)
    {
        if (callbackContext.started)
        {
            if (!EventSystem.current.IsPointerOverGameObject())
                this.isShooting = true;
        }

        if (callbackContext.canceled)
        {
            this.isShooting = false;
        }
    }

    private void Secondary(InputAction.CallbackContext callbackContext)
    {
        if (callbackContext.started)
        {
            if (this.CurrentItem != null && this.CurrentItem.ItemData is Weapon weapon)
                weapon.ZoomIn();
        }

        if (callbackContext.canceled)
        {
            if (this.CurrentItem != null && this.CurrentItem.ItemData is Weapon weapon)
                weapon.ZoomOut();
        }
    }

    private void Respawn(InputAction.CallbackContext callback)
    {
        this.gameObject.GetComponent<CharacterController>().enabled = false;
        this.gameObject.transform.position = GlobalVariables.Instance.Spawnpoints[GlobalVariables.Instance.CurrentSpawnIDX];
        this.gameObject.GetComponent<CharacterController>().enabled = true;

        this.DeathScreen.gameObject.SetActive(false);

        InputHandler.Player.Jump.performed -= Respawn;

        this.inventory.UnEquipCurrentIDX();
        this.Health = 100f;

        Time.timeScale = 1f;
        GlobalVariables.Instance.InUI = false;
    }

    private void SubscribeInputs()
    {
        InputHandler.Weapons.Reload.performed += this.Reload;
        InputHandler.Player.OpenInv.performed += this.OpenInv;

        // Shooting
        InputHandler.Items.Primary.started += this.Primary;
        InputHandler.Items.Primary.canceled += this.Primary;

        // Scoping
        InputHandler.Items.Secondary.started += this.Secondary;
        InputHandler.Items.Secondary.canceled += this.Secondary;
    }

    private void UnsubscribeInputs()
    {
        InputHandler.Weapons.Reload.performed -= this.Reload;

        // Inventory
        InputHandler.Player.OpenInv.performed -= this.OpenInv;
        InputHandler.General.MenuClose.performed -= this.CloseInv;

        // Shooting
        InputHandler.Items.Primary.started -= this.Primary;
        InputHandler.Items.Primary.canceled -= this.Primary;

        // Scoping
        InputHandler.Items.Secondary.started -= this.Secondary;
        InputHandler.Items.Secondary.canceled -= this.Secondary;
    }
    #endregion

    #region Respawning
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
    #endregion

    #region Publics
    public static void MouseLock(bool lockMouse)
    {
        if (lockMouse)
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
    public void UpdateHP(float ammount)
    {
        this.Health = ammount;
    }
    #endregion
}
