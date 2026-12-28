using System.Security.Claims;
using AgainExamShopBook.ImagesServices;
using AgainExamShopBook.Services;
using Microsoft.AspNetCore.Mvc;
using AgainExamShopBook.Dtos.Books;
using AgainExamShopBook.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.RateLimiting;

namespace AgainExamShopBook.Controller;

[Route("api/books")]
[ApiController]

[EnableRateLimiting("sliding_window")]
public class BookController :ControllerBase
{
    private readonly IBooksService _booksService;
    private readonly ImagesSystem _imagesSystem;
    public BookController(IBooksService booksService, ImagesSystem imagesSystem)
    {
        _imagesSystem = imagesSystem;
        _booksService = booksService;
    }

    [HttpGet("GetBooks")]
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(409)]
    [AllowAnonymous]
    public async Task<IActionResult> GetBooks()
    {
        try
        {
           
            var result =await _booksService.GetAllBooksAsync();
            return Ok(result); 
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
   
    }
    [HttpGet("GetBook/{bookId:int}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(BooksResponse), 200)]
    public async Task<IActionResult> GetByIdBook([FromRoute] int bookId)
    {
   
        try
        {
            var result = await _booksService.GetBookByIdAsync(bookId);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

}