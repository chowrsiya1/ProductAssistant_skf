using ProductAssistant.Domain.Entities;

namespace ProductAssistant.Application.Interfaces;

public interface IDatasheetRepository
{
    // Task<string?> FindAttributeAsync(string designation,string attributeName);
    Task<string?> GetProductJsonAsync(string designation);
}