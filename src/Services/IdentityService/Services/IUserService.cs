using IdentityService.Models;

namespace IdentityService.Services
{
    public interface IUserService
    {
        Task<string?> AuthenticateAsync(LoginRequest request);
    }
}
