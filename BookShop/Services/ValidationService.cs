using BookShop.Models;

namespace BookShop.Services;

public class ValidationService 
{
   private readonly List<string> _forbiddenWords = new List<string> { "заборонені слова", "Війна", "Лев" };

   public bool IsDescriptionValid(string? description, out string? errorMessage)
   {
    errorMessage = null;

    if (string.IsNullOrWhiteSpace(description))
    {
     return true;
    }

    string lowerDescription = description.ToLowerInvariant();

    foreach (var word in _forbiddenWords)
    {
     if (lowerDescription.Contains(word))
     {
      errorMessage = $"Опис містить заборонене слово: '{word}'.";
      return false;
     }
    }

    return true;
   }
  }
      
   