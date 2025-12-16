using System.ComponentModel.DataAnnotations;

namespace BookShop.Models;

public class Book
{
    public int Id { get; set; }
    
    
    [Required(ErrorMessage = "Потрібно Ввести імя")]
    public string Name { get; set; }
    
    [Range( 1900 , 2025 , ErrorMessage = "Потрібно ввести рік видання")]
    public int Year { get; set; }
    
    [Required(ErrorMessage = "Потрібно Ввести Автора")]
    public string Author { get; set; }
    
    public string? Description { get; set; }
}