using Unity.VisualScripting;
using UnityEngine;

public class Door: Interactable
{
    private bool opened = false;
    private bool rotating = false;
    [SerializeField] private float rotated;
    protected override void Start()
    {
        this.InteractionText = "Open Door";
        this.textHeightOffset = 0f;
        this.holdDuration = 0.0001f;
    }
    protected override void Update()
    {
        base.Update();
        if (this.rotating)
            UpdateDoorState();
        
    }

    protected override void Interact(Entity interacting_entity)
    {
        if (!rotating)
        {
            this.rotating = true;
            this.opened = !this.opened;
        }
    }

    private void UpdateDoorState()
    {
        if (this.opened) 
            if (!(this.rotated >= 90f))
            {
                Vector3 vector3 = new Vector3(180f, 0f, 0f);
                this.transform.Rotate(vector3*Time.deltaTime);
                this.rotated += 180f * Time.deltaTime;
            }
            else
            {
                rotating = false;
            }
        if (!this.opened)
            if (!(this.rotated <= 0f))
            {
                Vector3 vector3 = new Vector3(-180f, 0f, 0f);
                this.transform.Rotate(vector3 * Time.deltaTime);
                this.rotated -= 180f * Time.deltaTime;
            }
            else
                rotating = false;
    }
}
