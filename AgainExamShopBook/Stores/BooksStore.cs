using AgainExamShopBook.Interface;
using AgainExamShopBook.Moduls;
using AgainExamShopBook.Services;
using Microsoft.EntityFrameworkCore;

namespace AgainExamShopBook.Stores;

public class BooksStore : IBooksStore
{
    public AppDbContext DbContext;
    public BooksStore(AppDbContext dbContext)
    {
        DbContext = dbContext;
    }


    public async Task<IEnumerable<Books>> GetAllBooksAsync()
    {
        
       return await DbContext.Books
           .AsNoTracking()
           .Include(b => b.Images)
           .Include(p=>p.Publisher)
      
           .Include(p=>p.Author)
          
           .ToListAsync();
    }

    public async Task<Books> GetBookByIdAsync(int id)
    {
        var bookid = await DbContext.Books
            .AsNoTracking()
            .Include(b => b.Images)
            .Include(p=>p.Publisher)
      
            .Include(p=>p.Author)
         
            .FirstOrDefaultAsync(p=>p.Id == id);
        if (bookid == null)
        {
            throw new KeyNotFoundException("Book not found");
        }
        return bookid;
        
    }
}