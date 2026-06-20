using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SaveDataEntities
{
    public List<EntitySerialize> SerializeEntities = new();

    public SaveDataEntities() { }

    public void GatherSceneEntities()
    {
        this.SerializeEntities.Clear();
        foreach (Player entity in Object.FindObjectsByType<Player>(FindObjectsSortMode.None))
        {
            if (entity is Player player)
            {
                this.SerializeEntities.Add(new PlayerSerialize(player));
            }
        }
    }

    public void Load()
    {
        foreach (Player existingEntity in Object.FindObjectsByType<Player>(FindObjectsSortMode.None))
        {
            if (existingEntity is Player)
                continue;
            //Object.Destroy(existingEntity.gameObject);
        }

        Player livePlayer = Object.FindAnyObjectByType<Player>();

        foreach (EntitySerialize entityData in SerializeEntities)
        {
            if (entityData is PlayerSerialize && livePlayer != null)
            {
                entityData.UpdateValues(livePlayer);
                continue;
            }

            //GameObject prefabTemplate = IDToPrefab.GetPrefab(entityData.prefabID);

            //if (prefabTemplate != null)
            //{
            //    GameObject newInstance = Object.Instantiate(prefabTemplate);
            //    Entity entityComponent = newInstance.GetComponent<Entity>();

            //    entityData.UpdateValues(entityComponent);
            //}
        }

        Debug.Log("[i] World loaded. Existing player updated, volatile entities re-spawned.");
    }
}
