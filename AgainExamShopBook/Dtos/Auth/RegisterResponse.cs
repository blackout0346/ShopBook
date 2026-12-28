namespace AgainExamShopBook.Dtos.Auth
{
    public class RegisterResponse
    {
        public int UserId { get; set; }
        public string Login { get; set; } = string.Empty;
        public string Token { get; set; }
    }
}
