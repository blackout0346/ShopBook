using AgainExamShopBook.Interface;

using BCryptNet;

namespace AgainExamShopBook.Stores
{
    public class HashPassword : IHashPassword
    {
        const int workFactor = 12;
        public async Task<string> HashPasswordAsync(string password)
        {
            return  await Task.Run(() => BCrypt.HashPassword(password, workFactor));
        }
       
        public async Task<bool> VerifyPasswordAsync(string password, string hashedPassword)
        {
            return await Task.Run(() => BCrypt.Verify(password, hashedPassword));
        }

    }
}
