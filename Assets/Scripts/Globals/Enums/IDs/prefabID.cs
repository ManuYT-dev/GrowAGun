using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

[JsonConverter(typeof(StringEnumConverter))] // Gemini prompt: How can i save a enum with its string name
public enum PrefabID
{
    Null,
    Cube_Seed,
    MuzzleFlash,
    Skateboard,

    Pot_gold,
    Pot_red,
    Pot_blue,
    Pot_hologram,

    SeedDetektor,
    BaseNPC,
    CivilianNPC,
    HostileNPC,

    Glock_Seed,
    Deagle_Seed,
    MP5_Seed,
    Ak47_Seed,
    M4A4_Seed,
    AWP_Seed,

    Glock_Gun,
    Deagle_Gun,
    MP5_Gun,
    AK47_Gun,
    M4A4_Gun,
    AWP_Gun,

    RifleMagazine,
    PistolMagazine,
    DeagleMagazine,
    MP5Magazine,
    DrumMag,

    MuzzleBoost,
    Ground_Seed,
    Optic_C,
}
