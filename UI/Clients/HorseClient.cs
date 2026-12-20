using static Shared.Dtos.HorseDtos.HorseDto;

namespace UI.Clients
{
    public class HorseClient
    {
        private readonly HttpClient _httpClient;

        public HorseClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<HttpResponseMessage> GenerateHorseAsync ()
        {
            var response = await _httpClient.PostAsync("api/Horse/generate-horse", null);


            return response;
        }

        public async Task<HorseInfoDto> GetHorseByIdAsync(Guid horseId)
        {
            var response = await _httpClient.GetAsync($"api/Horse/get-horse-by-id/{horseId}");

            if (response.StatusCode == System.Net.HttpStatusCode.NoContent)
                return null;

            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<HorseInfoDto>();

        }

        public async Task<List<HorseInfoDto>> GetRandomHorsesAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<HorseInfoDto>>("api/Horse/get-random-horses")

                ?? new List<HorseInfoDto>();
        }

    }
}


