using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

[JsonConverter(typeof(StringEnumConverter))]
public enum itemIDs
{
    Null,
    Weapon,
    Skateboard,
    SeedDetektor,
}
