using AgainExamShopBook.Dtos.Auth;

namespace AgainExamShopBook.Interface
{
    public interface IAuthService
    {
        Task<RegisterResponse> RegisterAsync(RegisterRequest registerRequest);
        Task<LoginResponse> LoginAsync(LoginRequest loginRequest);

    }
}
