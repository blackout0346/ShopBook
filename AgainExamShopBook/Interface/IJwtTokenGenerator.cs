using AgainExamShopBook.Moduls;

namespace AgainExamShopBook.Interface;

public interface IJwtTokenGenerator
{
    string GenerateToken(Users user);
}