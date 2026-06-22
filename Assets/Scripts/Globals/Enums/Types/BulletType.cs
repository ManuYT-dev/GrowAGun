using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

[JsonConverter(typeof(StringEnumConverter))]
public enum BulletType
{
    Null,
    Bullet_5x56,
    Bullet_9mm,
    Bullet_308
}
