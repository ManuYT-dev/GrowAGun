[System.Serializable]
public class EntitySerialize
{
    public float Health;
    public SerializableVector3 Position;
    public SerializableQuaternion Rotation;
    public PrefabID prefabID;


    // Wird gebraucht weil der JSON serializer es will
    public EntitySerialize() { }

    public EntitySerialize(Entity entity)
    {
        this.Health = entity.Health;
        this.Position = new(entity.transform.position);
        this.Rotation = new(entity.transform.rotation);
        this.prefabID = entity.prefabID;
    }

    public virtual void UpdateValues(Entity entity)
    {
        entity.Health = this.Health;
        entity.transform.SetPositionAndRotation(this.Position.ToVector3(), this.Rotation.ToQuaternion());
        entity.prefabID = this.prefabID;
    }
}
