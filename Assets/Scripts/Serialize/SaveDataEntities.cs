using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[System.Serializable]
public class SaveDataEntities
{
    public List<EntitySerialize> SerializeEntities = new List<EntitySerialize>();

    public SaveDataEntities() { }

    public void GatherSceneEntities()
    {
        this.SerializeEntities.Clear();
        foreach (Entity entity in Object.FindObjectsByType<Entity>(FindObjectsSortMode.None))
        {
            if (entity is Player player)
            {
                this.SerializeEntities.Add(new PlayerSerialize(player));
            }
            else
            {
                this.SerializeEntities.Add(new EntitySerialize(entity));
            }
        }
    }

    public void Load()
    {
        foreach (Entity existingEntity in Object.FindObjectsByType<Entity>(FindObjectsSortMode.None))
        {
            if (existingEntity is Player)
                continue;
            Object.Destroy(existingEntity.gameObject);
        }

        Player livePlayer = Object.FindAnyObjectByType<Player>();

        foreach (EntitySerialize entityData in SerializeEntities)
        {
            if (entityData is PlayerSerialize && livePlayer != null)
            {
                entityData.UpdateValues(livePlayer);
                continue;
            }

            // GameObject prefabTemplate = IDToClass.GetPrefabByID(entityData.PrefabID);
            GameObject prefabTemplate = Resources.Load<GameObject>("Cube (3)");

            if (prefabTemplate != null)
            {
                GameObject newInstance = Object.Instantiate(prefabTemplate);
                Entity entityComponent = newInstance.GetComponent<Entity>();

                entityData.UpdateValues(entityComponent);
            }
        }

        Debug.Log("[i] World loaded. Existing player updated, volatile entities re-spawned.");
    }
}
