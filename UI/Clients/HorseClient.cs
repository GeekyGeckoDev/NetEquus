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

    }
}


