namespace UI.Authentication
{
    public interface ITokenStore
    {
        Task SetAsync(string token);
        Task<string?> GetAsync();
    }
}
