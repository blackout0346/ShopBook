using AgainExamShopBook.Interface;
using AgainExamShopBook.Moduls;
using AgainExamShopBook.Dtos;
using AgainExamShopBook.Dtos.Auth;

namespace AgainExamShopBook.Services
{
    public class AuthService : IAuthService
    {
        private readonly IHashPassword _hashPassword;
        private readonly IUserStore _userStore;


        private readonly IJwtTokenGenerator _tokenService;

        public AuthService(IHashPassword hashPassword, IUserStore userStore,
            IJwtTokenGenerator tokenService)
        {

 
            _hashPassword = hashPassword;
            _userStore = userStore;
            _tokenService = tokenService;
        }

        async Task<RegisterResponse> IAuthService.RegisterAsync(RegisterRequest registerRequest)
        {
            var exists = await _userStore.ExistsByLoginAsync(registerRequest.Login);
            if (exists)
            {

                throw new Exception("Такой пользователь уже есть");
            }

            var hashpassword = await _hashPassword.HashPasswordAsync(registerRequest.Password);

            var user = new Users
            {
                Login = registerRequest.Login,
                HashPassword = hashpassword,
      
            };

            await _userStore.AddAsync(user);

            return new RegisterResponse
            {
                Login = user.Login,
                UserId = user.Id,
                Token = _tokenService.GenerateToken(user)
            };
        }

        async Task<LoginResponse> IAuthService.LoginAsync(LoginRequest loginRequest)
        {
            
            var user = await _userStore.FindByLoginAsync(loginRequest.Login);
            if (user == null)
            {
        
                throw new UnauthorizedAccessException("Неверный логин или пароль.");
            }
         
            var hashpaswword = await _hashPassword.VerifyPasswordAsync(loginRequest.Password, user.HashPassword);

            if (!hashpaswword)
            {
  
                throw new UnauthorizedAccessException("Неверный логин или пароль.");
            }

 
          
            return new LoginResponse
            {
                Login = user.Login,
                UserId = user.Id,
                Token = _tokenService.GenerateToken(user)
            };
        }

       
    }
}