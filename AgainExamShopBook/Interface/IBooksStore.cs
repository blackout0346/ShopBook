using AgainExamShopBook.Moduls;

namespace AgainExamShopBook.Interface;

public interface IBooksStore
{
    public Task<IEnumerable<Books>> GetAllBooksAsync();
    public Task<Books> GetBookByIdAsync(int id);
    
}