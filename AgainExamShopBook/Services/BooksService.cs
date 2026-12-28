using AgainExamShopBook.Dtos.Books;
using AgainExamShopBook.Interface;
using AgainExamShopBook.Moduls;

namespace AgainExamShopBook.Services;

public class BooksService : IBooksService
{
    private readonly IBooksStore _booksStore;

    public BooksService(IBooksStore booksStore)
    {
        _booksStore = booksStore;
    }
    public async Task<IEnumerable<BooksResponse>> GetAllBooksAsync()
    {
        var book =await _booksStore.GetAllBooksAsync();
        var response = book.Select(MapToBooksResponse);
        return response;
    }

    public async Task<BooksResponse> GetBookByIdAsync(int id)
    {
        var book = await _booksStore.GetBookByIdAsync(id);
        var response = MapToBooksResponse(book);
        return response;
    }
    public BooksResponse MapToBooksResponse(Books books)
    {
        return new BooksResponse
        {
            Id =  books.Id,
            Title = books.Title,
            Author = books.Author.Name,
            Description = books.Description,
            Publisher = books.Publisher.Name,
            Images = books.Images?
                .OrderBy(p=>p.Id)
                .ThenBy(img => img.Id)
                .Select(img => img.Url)
                .ToList() ?? new List<string>(),
        };
    }
}