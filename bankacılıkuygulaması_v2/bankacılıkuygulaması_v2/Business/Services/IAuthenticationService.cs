using bankacılıkuygulaması_v2.Models;

namespace bankacılıkuygulaması_v2.Business.Services
{
    /// <summary>
    /// Kimlik doğrulama servisi interface'i
    /// </summary>
    public interface IAuthenticationService
    {
        Task<User?> LoginAsync(string username, string password);
        Task<User> RegisterAsync(string username, string password, string email, string firstName, string lastName, string? tckn = null, string? phoneNumber = null);
        string HashPassword(string password);
        bool VerifyPassword(string password, string hash);
    }
}

