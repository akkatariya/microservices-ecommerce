using IdentityService.Models;
using IdentityService.Repositories;
using Microsoft.AspNetCore.Identity;

namespace IdentityService.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;
        private readonly ITokenService _tokenService;
        private readonly PasswordHasher<User> _hasher = new();

        public UserService(IUserRepository repo, ITokenService tokenService)
        {
            _repo = repo;
            _tokenService = tokenService;
        }

        public async Task<string?> AuthenticateAsync(LoginRequest request)
        {
            var user = await _repo.GetByUsernameAsync(request.Username);
            if (user == null) return null;

            var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
            if (result == PasswordVerificationResult.Failed) return null;

            return _tokenService.GenerateToken(user);
        }
    }
}
