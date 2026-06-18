using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

[JsonConverter(typeof(StringEnumConverter))]

public enum Enum_PlayerPrefs
{
    # region PlayerData
    Money,
    ASP,
    HP,
    CurrentASPStage,
    # endregion

    # region PlayerSettings
    PlayerFOV,
    MouseSensitivity,
    UserKeybinds,
    ResolutionIndex,
    # endregion

    # region SoundSettings
    General_Volume,
    Music_Volume,
    SFX_Volume,
    #endregion
}
