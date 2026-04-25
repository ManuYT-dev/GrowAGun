using Unity.VisualScripting;
using UnityEngine;

public class Door: Interactable
{
    protected override void Start()
    {
        this.InteractionText = "Hallo";
        this.textHeightOffset = 0f;
    }

    protected override void Update()
    {
        base.Update();
    }
    protected override void Interact(Entity interacting_entity)
    {
        this.gameObject.transform.Rotate(9f, 9f, 9f);
    }
}
