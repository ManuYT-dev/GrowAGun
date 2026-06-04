using UnityEngine;

public class Door: Interactable
{
    private bool opened = false;
    private bool rotating = false;
    [SerializeField] private float time = 1f;
    [SerializeField] private float rotated;
    private Vector3 DoorSize;
    private Vector3 DoorPosition;
    private Vector3 RotationPoint;
    [SerializeField] private float scale = 1f;
    public override void Start()
    {
        base.Start();
        this.InteractionText = "Open Door";
        this.textHeightOffset = 0f;
        this.DoorSize = this.transform.localScale / scale;
        this.DoorPosition = this.transform.position;
        this.RotationPoint = new Vector3(DoorPosition.x - DoorSize.x / 2, DoorPosition.y, DoorPosition.z);
        Debug.Log("[i] Door initialized");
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
        {
            if (this.rotated < 90f)
            {
                float angleOnFrame = 90f * Time.deltaTime / this.time;
                float angleclamped = Mathf.Min(angleOnFrame, 90f - this.rotated);
                this.transform.RotateAround(RotationPoint, Vector3.up, angleclamped);
                this.rotated += angleclamped;
            }
            else
            {
                this.rotated = 90f;
                rotating = false;
            }
        }
        else
        {
            if (this.rotated > 0f)
            {
                float angleOnFrame = 90f * Time.deltaTime / this.time;
                float angleclamped = Mathf.Min(angleOnFrame, this.rotated);
                this.transform.RotateAround(RotationPoint, Vector3.up, -angleclamped);
                this.rotated -= angleclamped;
            }
            else
            {
                this.rotated = 0f;
                rotating = false;
            }
        }
    }
}
