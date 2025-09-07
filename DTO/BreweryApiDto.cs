using BreweryApi.Helpers;
using System.Text.Json.Serialization;

namespace BreweryApi.DTO
{
    public class BreweryApiDto
    {
        public string id { get; set; } = "";
        public string? name { get; set; }
        public string? city { get; set; }
        public string? phone { get; set; }

        [JsonConverter(typeof(StringOrNumberConverter))]
        public string? latitude { get; set; }

        [JsonConverter(typeof(StringOrNumberConverter))]
        public string? longitude { get; set; }
    }
}
