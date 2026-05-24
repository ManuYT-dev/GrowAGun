using Newtonsoft.Json.Converters;
using Newtonsoft.Json;

[JsonConverter(typeof(StringEnumConverter))]
public enum scriptableIDs
{
    Null,
    Glock,
    Skateboard,
    SeedDetektor,
    MP5,
}
