using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

[JsonConverter(typeof(StringEnumConverter))]
public enum ItemType
{
    Null,
    Weapon,
    Skateboard,
    Pot,
    SeedDetector,
    Attachment,
    Seed,
    Magazine
}