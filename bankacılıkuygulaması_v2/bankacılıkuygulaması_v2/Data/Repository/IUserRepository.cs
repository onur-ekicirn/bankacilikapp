using bankacılıkuygulaması_v2.Models;

namespace bankacılıkuygulaması_v2.Data.Repository
{
    /// <summary>
    /// Kullanıcı repository interface'i
    /// </summary>
    public interface IUserRepository
    {
        Task<User?> GetByUsernameAsync(string username);
        Task<User?> GetByIdAsync(int userId);
        Task<User> CreateAsync(User user);
        Task<bool> UsernameExistsAsync(string username);
        Task<bool> EmailExistsAsync(string email);
    }
}

