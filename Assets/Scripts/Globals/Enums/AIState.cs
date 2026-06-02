using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

[JsonConverter(typeof(StringEnumConverter))]
public enum AIState
{
    Guarding,
    Patrolling,
    Chasing,
    Returning,
    Waiting,
    Shooting,
}
