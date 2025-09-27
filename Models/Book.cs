using System.Text.Json;
using Newtonsoft.Json;

namespace Dz9.Models
{
    public class Book
    {
        [JsonProperty("id")] // Use JsonPropertyName instead of JsonProperty
        public string Id { get; set; } = default!;

        public string Name { get; set; } = default!;

        public string Author { get; set; } = default!;

        public string Publisher { get; set; } = default!;

        public int Year { get; set; }

        public int Pages { get; set; }

        override public string ToString()
        {
            JsonSerializerOptions options = new JsonSerializerOptions()
            {
                WriteIndented = true,
            };
            return System.Text.Json.JsonSerializer.Serialize(this, options);
        }
    }
}
