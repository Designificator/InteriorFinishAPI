using Newtonsoft.Json;

namespace InteriorFinishAPI.Models
{
    public abstract class Element
    {
        public int UID { get; protected set; }
        public string Name { get; protected set; }
        [JsonProperty("Finishing1")]
        public Material FirstLayer { get; set; }
        [JsonProperty("Finishing2")]
        public Material FinishLayer { get; set; }

    }
}
