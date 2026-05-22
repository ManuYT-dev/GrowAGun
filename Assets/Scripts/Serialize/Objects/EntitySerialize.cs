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
}
