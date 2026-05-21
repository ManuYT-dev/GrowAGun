using Newtonsoft.Json;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[System.Serializable]
public class EntitySerialize
{
    public float Health;
    public SerializableVector3 Position;
    public SerializableQuaternion Rotation;
    private static string fileName = "EntitySaves.json";


    // Wird gebraucht weil der JSON serializer es will
    public EntitySerialize() { }

    public EntitySerialize(Entity entity)
    {
        this.Health = entity.Health;

        this.Position = new(entity.transform.position);
        this.Rotation = new(entity.transform.rotation);
    }

    public virtual void UpdateValues(Entity entity)
    {
        entity.Health = this.Health;

        entity.transform.SetPositionAndRotation(this.Position.ToVector3(), this.Rotation.ToQuaternion());
    }

    public static void SaveAllEntities()
    {
        List<EntitySerialize> dataToSave = new();
        foreach (Entity entity in Object.FindObjectsByType<Entity>(FindObjectsSortMode.None))
        {
            if (entity is Player player)
            {
                dataToSave.Add(new PlayerSerialize(player));
            }
            else
            {
                dataToSave.Add(new EntitySerialize(entity));
            }
        }

        string json = JsonConvert.SerializeObject(dataToSave, GlobalVariables.Instance.Settings);
        string saveDirectory = Path.GetFullPath(Path.Combine(Application.dataPath, "../Saves"));
        File.WriteAllText(Path.Combine(saveDirectory, fileName), json);
        Debug.Log("[i] Succesfully saved AllEntitiess");
    }

    public static void LoadAllEntities(string json, List<Entity> liveSceneEntities)
    {
        List<EntitySerialize> loadedData = JsonConvert.DeserializeObject<List<EntitySerialize>>(json, GlobalVariables.Instance.Settings);

        for (int i = 0; i < loadedData.Count; i++)
        {
            Entity liveEntity = liveSceneEntities[i];
            loadedData[i].UpdateValues(liveEntity);
        }
    }
}
