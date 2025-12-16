using BookShop.Interfaces;
using BookShop.Models;
using Microsoft.AspNetCore.Mvc;

namespace BookShop.Controllers;
[ApiController]
[Route("api/books")]
public class BookController : ControllerBase
{
    private readonly IBookService _bookService;
    public BookController(IBookService bookService)
    {
        _bookService = bookService;
    }

    [HttpGet]
    public IEnumerable<Book> GetAllBooks()
    {
        return _bookService.GetAllBooks();
    }
    [HttpGet("{id}")]
    public Book? GetBookById(int id)
    {
        var bookid = _bookService.GetBookById(id);
        if (bookid == null) return null;
        return bookid;
    }

    [HttpPost]
    public IActionResult AddBook([FromBody]Book newBook)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        _bookService.AddBook(newBook);
        return Ok(newBook);
    }

    [HttpPut("{id}")]
    public IActionResult UpdateBook(int id, [FromBody] Book updateBook)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        updateBook.Id = id;
        return Ok(updateBook);
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteBook(int id)
    {
        bool deleted = _bookService.DeleteBook(id);
        if(!deleted) return NotFound($"книгу за {id} не знайдено");
        return NoContent();
    }
}
