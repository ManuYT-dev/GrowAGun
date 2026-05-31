using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

[JsonConverter(typeof(StringEnumConverter))] // Gemini prompt: How can i save a enum with its string name
public enum PrefabID
{
    Null,
    Cube_Seed,
    MuzzleFlash,
    Skateboard,
    Pistol_Gun,
    MP5_Gun,
    red_plant_pot,
    gold_plant_pot,
    Pot_hologram,
    SeedDetektor,
    BaseNPC,
    CivilianNPC,
    HostileNPC,
}
