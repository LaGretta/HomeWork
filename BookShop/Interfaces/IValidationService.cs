namespace BookShop.Interfaces;

public interface IValidationService
{
    bool IsDescriptionValid(string? description, out string? errorMessage);
}