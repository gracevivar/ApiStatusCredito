using ApiStatusCredit.Dtos;

namespace ApiStatusCredit.Services.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponse> LoginAsync(LoginRequest request);
        Task<UserResponse> RegisterUserAsync(UserRequest request);
    }
}
