using Newtonsoft.Json;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class WorldItem : Interactable
{
    #region Variables
    [Header("State")]
    public bool IsEquipped { get; private set; } = false;
    public bool Pickupable = true;
    [SerializeField] protected bool _IsOnGround = true;
    [SerializeField] private scriptableID _scriptableID;

    public Action EventUpdate;
    public Action EventDestroy;
    public Action<Entity> EventInteract;
    public Action<Transform> EventEquip;
    public Action EventUnEquip;
    public Action EventPickup;
    public Action EventDrop;
    #endregion

    #region Properties
    [SerializeReference] private Item _itemData;
    public Item ItemData
    {
        get { return _itemData; }
        private set { _itemData = value; }
    }

    public scriptableID ScriptableID
    {
        get { return _scriptableID; }
        private set { _scriptableID = value; }
    }

    public Entity ItemOwner { get; private set; }

    protected bool IsOnGround
    {
        get
        {
            return _IsOnGround;
        }
        set
        {
            _IsOnGround = value;
            if (value)
            {
                this.ShowText(this.ItemOwner);
            }
            else
            {
                this.HideText();
            }
        }
    }
    #endregion

    #region Inits
    public override void Start()
    {
        base.Start();
        // Gemini start: how can i get the key that needs to be pressed to interact with items
        string keyboardKey = InputHandler.Items.Interact.GetBindingDisplayString(
        0,
        "Keyboard&Mouse"
        );
        this.InteractionText = $"{keyboardKey} to pickup";
        // Gemini end
        this.CreateItemData();

        if (this.TryGetComponent(out Rigidbody rigidbody))
        {
            this.EventEquip += _ => {
                rigidbody.useGravity = false;
                rigidbody.constraints = RigidbodyConstraints.FreezeAll;
            };
            this.EventDrop += () => {
                rigidbody.useGravity = true;
                rigidbody.constraints = RigidbodyConstraints.None;
            };
        }

        Debug.Log("[i] WorldItem started");
    }

    protected override void Update()
    {
        base.Update();
        this.EventUpdate?.Invoke();
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        this.EventDestroy?.Invoke();
    }

    public void Initialize(Item itemData)
    {
        this.ItemData = itemData;
        this.ItemData.worldItem = this;       

        Debug.Log("[i] WorldItem initialized");
    }

    public void CreateItemData()
    {
        if (this.ScriptableID == scriptableID.Null)
            throw new Exception("No Item or ItemID defined");

        if (this.ItemData != null)
        {
            Debug.LogWarning("[w] ItemData is already created can�t create again");
            return;
        }

        this.ItemData = IDToClass.CreateItem(this.ScriptableID, this);
    }
    #endregion

    #region Saveing
    public void LoadIntoInventory(Entity owner)
    {
        this.ItemOwner = owner;
        this.ItemData.ItemInventory = owner.gameObject.GetComponent<Inventory>();
        this.IsOnGround = false;

        if (this.gameObject.TryGetComponent(out Collider collider))
        {
            collider.enabled = false;
        }

        if (this.TryGetComponent(out Rigidbody rigidbody))
        {
            rigidbody.useGravity = false;
            rigidbody.constraints = RigidbodyConstraints.FreezeAll;
        }
    }

    public void Load(WorldItemSerialize worldItemSerialize)
    {
        this.ScriptableID = worldItemSerialize.ScriptableID;

        if (worldItemSerialize.SavedItemData != null && IDToScriptable.TryGetObject(worldItemSerialize.ScriptableID, out ItemScriptable scriptable))
        {
            this.ItemData = IDToClass.CreateItem(scriptable.ScriptableID, this);
            string savedJson = JsonConvert.SerializeObject(worldItemSerialize.SavedItemData);
            JsonConvert.PopulateObject(savedJson, this.ItemData);

            this.ItemData.Load(scriptable, this);

            worldItemSerialize.SavedItemData.Delete();
        }

        Debug.Log("[i] WorldItem loaded");
    }
    #endregion

    #region Overrides
    public virtual void UnEquip()
    {
        this.IsEquipped = false;
        this.IsOnGround = false;
        this.Hide();

        this.EventUnEquip?.Invoke();
        Debug.Log("[i] WorldItem unequiped");
    }

    public override void ShowText(Entity entity)
    {
        if (!this.IsOnGround || ! this.Pickupable)
            return;
        base.ShowText(entity);
    }

    protected override void Interact(Entity interactingEntity)
    {
        if (this.Pickupable)
        {
            this.Pickup(interactingEntity);

            this.EventInteract?.Invoke(interactingEntity);
            Debug.Log("[i] WorldItem interacted");
        }
    }
    #endregion

    #region WorldObjects
    public void Equip(Transform hand)
    {
        // Hand ist der Ort wo das Item sein soll/gehalten werden soll.
        this.transform.SetParent(hand);
        this.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
        this.IsEquipped = true;
        this.IsOnGround = false;
        this.Show();

        this.EventEquip?.Invoke(hand);
        Debug.Log("[i] WorldItem equiped");
    }

    public void Drop()
    {
        this.IsOnGround = true;
        this.IsEquipped = false;
        this.gameObject.transform.SetParent(null);
        this.ItemData.ItemInventory = null;

        if (this.gameObject.TryGetComponent(out Collider collider))
        {
            collider.enabled = true;
        }

        this.EventDrop?.Invoke();

        if (this.ItemOwner != null && this.ItemOwner.TryGetComponent(out CharacterController controller))
        {
            this.GetComponent<Rigidbody>().linearVelocity = controller.velocity;

            Collider playerCollider = controller.GetComponent<Collider>();
            Collider itemCollider = this.GetComponent<Collider>();

            // Ignore collision temporarilie so that items don´t fling across the world
            if (playerCollider != null && itemCollider != null)
            {
                StartCoroutine(this.TemporarilyIgnoreCollision(playerCollider, itemCollider));
            }
        }
        
        this.ItemOwner = null;

        Debug.Log("[i] WorldItem droped");
    }

    protected void Hide()
    {
        Debug.Log("[i] WorldItem hidden");
        this.gameObject.SetActive(false);
    }

    protected void Show()
    {
        Debug.Log("[i] WorldItem enabled");
        this.gameObject.SetActive(true);
    }

    private IEnumerator TemporarilyIgnoreCollision(Collider player, Collider item)
    {
        Physics.IgnoreCollision(player, item, true);

        yield return new WaitForSeconds(0.5f);

        if (player != null && item != null)
        {
            Physics.IgnoreCollision(player, item, false);
        }
    }

    private void Pickup(Entity pickupEntity)
    {
        if (!this.IsOnGround)
            return;

        this.ItemOwner = pickupEntity;
        this.ItemData.ItemInventory = pickupEntity.gameObject.GetComponent<Inventory>();

        if (this.gameObject.TryGetComponent(out Collider collider))
        {
            collider.enabled = false;
        }

        if (this.ItemData.ItemInventory != null)
        {
            this.ItemData.ItemInventory.AddItem(this.ItemData);
        }

        this.EventPickup?.Invoke();
        Debug.Log("[i] WorldItem picked up");
    }
    #endregion
}
