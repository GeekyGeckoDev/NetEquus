using Shared.Dtos.GeneticDtos;

namespace UI.Clients
{
    public class GeneDefinitionClient
    {
        private readonly HttpClient _httpClient;

        public GeneDefinitionClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<bool> CreateGeneDefinitionAsync(GeneDefinitionCreateDto dto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/GeneDefinition/create-genedefinition", dto);

            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"{response}");
                return false;
                
            }

            return true;
        }
    }
}
