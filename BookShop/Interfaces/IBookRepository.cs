using BookShop.Models;

namespace BookShop.Interfaces;

public interface IBookRepository
{
    IEnumerable<Book> GetAllBooks();
  
    Book? GetBookById(int id);
  
    Book AddBook(Book newBook);
   
    Book? UpdateBook(Book updateBook);
    
    bool DeleteBook(int id);
}
