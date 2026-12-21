using InteriorFinishAPI.Models;
using Newtonsoft.Json;

namespace InteriorFinishAPI
{
    public class UnitsEnumConverter : JsonConverter
    {
        public override object ReadJson(JsonReader reader,
            Type objectType,
            object existingValue,
            JsonSerializer serializer)
        {
            var value = reader.Value.ToString();
            switch (value) {
                case ("шт"):
                    return Resource.Units.items;
                case ("чел.-ч"):
                    return Resource.Units.hh;
                case ("маш.-ч"):
                    return Resource.Units.mh;
                case ("м2"):
                    return Resource.Units.m2;
                case ("м3"):
                    return Resource.Units.m3;
                case ("т"):
                    return Resource.Units.t;
                default:
                    return Resource.Units.m2;
            }
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            var obj = (Resource.Units)value;

            // Write associative array field name
            writer.WriteValue(value.ToString().Substring(0, 1));
        }

        public override bool CanConvert(Type objectType)
        {
            return false;
        }
    }
}
