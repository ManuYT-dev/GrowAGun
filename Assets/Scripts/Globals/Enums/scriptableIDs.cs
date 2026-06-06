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
    Pot_gold,
    Pot_red,
    Pot_blue,
    Silencer,
    Optic_A,
    Optic_B,
    Optic_C,
}
