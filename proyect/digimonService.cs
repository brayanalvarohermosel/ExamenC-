using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using digimonApi;
using digimonModels.Models;

namespace digimonApi.Services
{
    public class ApiService
    {
        HttpClient client = new HttpClient();
        async Task<JsonDocument?> GetCharacterAsync(string name)
        {
            try
            {
                var response = await

                client.GetAsync($"https://rickandmortyapi.com/api/character/?name={name.ToLower()}");

                if (!response.IsSuccessStatusCode) return null;
                var content = await response.Content.ReadAsStringAsync();
                return JsonDocument.Parse(content);
            }
            catch { return null; }
        }

        public async Task<SavedDigimon?> GetItemAsync(string parameter)
        {

            string endpoint = $"https://digi-api.com/api/v1/digimon/{nombre}";

            HttpResponseMessage response = await client.GetAsync(endpoint);

            if (!response.IsSuccessStatusCode)
                return null;

            string content = await response.Content.ReadAsStringAsync();


            ApiResponse? apiResponse = JsonSerializer.Deserialize<ApiResponse>(content);

            if (apiResponse == null)
                return null;



            Digimon digimon = apiResponse.Results.First();



            return new SavedDigimon
            {
                Nombre = digimon.Nombre,
                Nivel = digimon.Nivel,
                Type = digimon.Type
            };
        }
    }
}