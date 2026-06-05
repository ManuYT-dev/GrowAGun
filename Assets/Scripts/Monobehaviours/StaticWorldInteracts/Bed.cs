using UnityEngine;

public class Bed: Interactable
{
    [SerializeField] private int IDX;
    protected override void Interact(Entity interactingEntity)
    {
        GlobalVariables.Instance.CurrentSpawnIDX = IDX;
        Debug.Log("[i] Selected Spawnpoint");
    }
}
