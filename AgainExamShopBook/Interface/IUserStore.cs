using AgainExamShopBook.Moduls;

namespace AgainExamShopBook.Interface;

public interface IUserStore
{
    Task<Users?> GetByLoginAsync(string login);
    public Task<Users?> FindByLoginAsync(string login);
    Task<Users?> GetByIdAsync(int id);
    Task AddAsync(Users user);
    Task<bool> ExistsByLoginAsync(string login);


}