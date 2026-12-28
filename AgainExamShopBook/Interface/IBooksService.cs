using AgainExamShopBook.Dtos.Books;

namespace AgainExamShopBook.Interface;

public interface IBooksService
{
    Task<IEnumerable<BooksResponse>> GetAllBooksAsync();
    Task<BooksResponse> GetBookByIdAsync(int id);
}