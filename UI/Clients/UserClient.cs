using Shared.Dtos.UserDtos;

namespace UI.Clients
{
    public class UserClient
    {
        private readonly HttpClient _httpClient;

        public UserClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<HttpResponseMessage> RegisterAsync(UserRegistrationDto dto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/User/register", dto);

            return response;
        }


    }
}
