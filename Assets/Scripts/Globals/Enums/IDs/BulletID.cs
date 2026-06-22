using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

[JsonConverter(typeof(StringEnumConverter))]
public enum BulletID
{
    Null,
    Normal_5x56,
    Premium_5x56,
    Normal_9mm,
    Premium_9mm,
    Normal_308,
    Premium_308,
}
