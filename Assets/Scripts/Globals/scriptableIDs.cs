using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

[JsonConverter(typeof(StringEnumConverter))]
public enum scriptableIDs
{
    Null,
    Glock,
    Skateboard,
    SeedDetektor,
    MP5,
}
