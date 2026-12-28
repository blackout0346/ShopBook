using System.Text.Json;
using AgainExamShopBook.Interface;
using AgainExamShopBook.Moduls;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;


namespace HomeSellerServer.StoreService
{
    public class UserStore : IUserStore
    {
    
        private readonly AppDbContext _appDbContext;

        public UserStore(AppDbContext appDbContext)
        {

            _appDbContext = appDbContext;
        }

        public async Task AddAsync(Users user)
        {
            await _appDbContext.Users.AddAsync(user);
            await _appDbContext.SaveChangesAsync();
        }

        public async Task<bool> ExistsByLoginAsync(string login)
        {
            return await _appDbContext.Users.AnyAsync(u => u.Login == login);
        }

        public async Task<Users?> FindByLoginAsync(string login)
        {
            return await _appDbContext.Users
                .AsNoTracking()
                .Where(e => e.Login == login)
                .Select(e => new Users 
                { 
                    Id = e.Id, 
                    Login = e.Login, 
                    HashPassword = e.HashPassword 
                })
                .FirstOrDefaultAsync();
        }
 
  


        public async Task<Users?> GetByIdAsync(int id)
        {

            var user = await _appDbContext.Users.FirstOrDefaultAsync(u => u.Id == id);
         

            return user;
        }

        public async Task<Users?> GetByLoginAsync(string login)
        {


            var user = await _appDbContext.Users.FirstOrDefaultAsync(u => u.Login == login);
            return user;
        }
    }
}