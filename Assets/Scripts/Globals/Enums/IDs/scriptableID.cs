using Newtonsoft.Json.Converters;
using Newtonsoft.Json;
using UnityEngine;

[JsonConverter(typeof(StringEnumConverter))]
public enum scriptableID
{
    [Header("Other")]
    Null,
    Skateboard,
    SeedDetektor,

    [Header("Pots")]
    Pot_gold,
    Pot_red,
    Pot_blue,
    Pot_hologram,

    [Header("Seeds")]
    Glock_Seed,
    Deagle_Seed,
    MP5_Seed,
    Ak47_Seed,
    M4A4_Seed,
    AWP_Seed,

    [Header("Gun")]
    Glock_Gun,
    Deagle_Gun,
    MP5_Gun,
    AK47_Gun,
    M4A4_Gun,
    AWP_Gun,
    
    [Header("Attachments")]
    MuzzleBoost,
    Optic_A,
    Optic_B,
    Optic_C,
    PistolMag,
    MP5Mag,
    RifleMag,
    DeagleMag,
    DrumMag,
}
