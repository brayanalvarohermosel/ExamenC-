using System.Text.Json.Serialization;

namespace digimonModels.Models
{
    
    public class ApiResponse
    {
        [JsonPropertyName("results")]
        public List<Digimon> Results { get; set; } = new();
    }

    public class Digimon
    {
        [JsonPropertyName("Nombre")]
        public string Name { get; set; } = "";

        [JsonPropertyName("Nivel")]
        public string Status { get; set; } = "";

        [JsonPropertyName("Type")]
        public string Species { get; set; } = "";
    }
    public class SavedDigimon
    {
        public string Nombre { get; set; } = "";
        public string Nivel { get; set; } = "";
        public string Type { get; set; } = "";
    }
}