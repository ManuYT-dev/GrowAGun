using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Unity;
using UnityEngine;

// Gemini start: How can i make my own custom save and load json class
public class GlobalItemConverter : JsonConverter
{
    public override bool CanConvert(Type objectType)
    {
        return typeof(Item).IsAssignableFrom(objectType);
    }

    public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
    {
        Item item = (Item)value;

        JsonSerializer localSerializer = new JsonSerializer();

        JObject jo = JObject.FromObject(item, localSerializer);
        jo.WriteTo(writer);
    }

    public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
    {
        if (reader.TokenType == JsonToken.Null)
        {
            Debug.LogWarning("[w] Given Token is null");
            return null;
        }

        JObject jsonObject = JObject.Load(reader);
        JToken TokenID = jsonObject.GetValue("ScriptableID");
        if (TokenID == null)
        {
            Debug.LogWarning("[w] Given TokenID has no ScriptableID");
            return null;
        }

        scriptableIDs id = TokenID.ToObject<scriptableIDs>();
        Item freshItem = IDToClass.CreateItem(id);

        JsonSerializer localSerializer = new JsonSerializer();
        using (JsonReader subReader = jsonObject.CreateReader())
        {
            localSerializer.Populate(subReader, freshItem);
        }

        return freshItem;
    }
}

// gemini end