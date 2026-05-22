using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

[JsonConverter(typeof(StringEnumConverter))] // Gemini prompt: How can i save a enum with its string name
public enum PrefabID
{
    Default_Empty,
    Cube_Seed,
    MuzzleFlash,
    Skateboard,
    Pistol_Gun
}
