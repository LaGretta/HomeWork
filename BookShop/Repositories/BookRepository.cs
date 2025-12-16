using BookShop.Interfaces;
using BookShop.Interfaces; 
using BookShop.Models;

namespace BookShop.Repositories;

public class BookRepository  : IBookRepository
{
    private readonly List<Book> _books;
    private int _nextid = 3;
    public BookRepository()
    {
        _books = new List<Book>
        {
            new Book { Id = 1, Name = "Book 1", Author = "Author 1", Year = 1999, Description = "Description 1" },
            new Book { Id = 2, Name = "Book 2", Author = "Author 2", Year = 2022, Description = "Description 2" },
        };
    }
    public IEnumerable<Book> GetAllBooks() =>  _books;
    public Book? GetBookById(int id) =>  _books.FirstOrDefault(b => b.Id == id);
    public Book AddBook(Book newBook)
    {
        newBook.Id = ++_nextid;
        _books.Add(newBook);
        return newBook;
    }
    public Book? UpdateBook(Book updateBook)
    {
        var ext = _books.FirstOrDefault(b => b.Id == updateBook.Id);
        if (ext == null) return null;
        
        ext.Year =  updateBook.Year;
        ext.Author = updateBook.Author;
        ext.Description = updateBook.Description;
        return ext;
    }
    public bool DeleteBook(int id)
    {
        var del = _books.FirstOrDefault(b => b.Id == id);
        if(del == null) return false;
        _books.Remove(del);
        return true;
    }
}