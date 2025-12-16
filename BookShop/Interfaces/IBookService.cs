using BookShop.Models;

namespace BookShop.Interfaces;

public interface IBookService
{
    IEnumerable<Book> GetAllBooks();
    Book? GetBookById(int id);
    
    (Book? Book , string Error) AddBook(Book newBook);
    (Book? Book , string Error) updateBook(Book updateBook);
    
    bool DeleteBook(int id);

}