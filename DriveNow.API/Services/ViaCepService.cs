using System.Text.Json;

namespace DriveNow.API.Services
{
    public class ViaCepService
    {
        private readonly HttpClient _httpClient;

        public ViaCepService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ViaCepResponse?> BuscarCepAsync(string cep)
        {
            cep = new string(cep.Where(char.IsDigit).ToArray());

            if (cep.Length != 8)
                return null;

            var response = await _httpClient.GetAsync($"{cep}/json/");

            if (!response.IsSuccessStatusCode)
                return null;

            var json = await response.Content.ReadAsStringAsync();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            return JsonSerializer.Deserialize<ViaCepResponse>(json, options);
        }
    }
}