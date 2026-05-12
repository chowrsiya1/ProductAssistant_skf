using System.Text.Json;
using Microsoft.Extensions.Logging;
using ProductAssistant.Application.Interfaces;
using ProductAssistant.Domain.Entities;

namespace ProductAssistant.Infrastructure.Repositories;

public class DatasheetRepository : IDatasheetRepository
{
    private readonly List<ProductDocument> _products = new();
    private readonly ILogger<DatasheetRepository> _logger;

    public DatasheetRepository(ILogger<DatasheetRepository> logger)
    {
        _logger = logger;

        var basePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Datasheets");

        LoadFile(Path.Combine(basePath, "6205.json"));
        LoadFile(Path.Combine(basePath, "6205 N.json"));
    }

    private void LoadFile(string path)
    {
        if (!File.Exists(path))
        {
            _logger.LogError("File not found: {Path}", path);
            return;
        }

        var json = File.ReadAllText(path);

        _logger.LogInformation("Loading file: {Path}", path);

        // Deserialize SINGLE object (not List)
        var product = JsonSerializer.Deserialize<ProductDocument>(json);

        if (product != null)
        {
            _products.Add(product);

            _logger.LogInformation("Loaded product: {Designation}", product.Designation);
        }
    }

    // public Task<string?> FindAttributeAsync(string designation, string attributeName)
    // {
    //     if (string.IsNullOrWhiteSpace(designation) ||
    //         string.IsNullOrWhiteSpace(attributeName))
    //         return Task.FromResult<string?>(null);

    //     //  safer product match
    //     // var product = _products.FirstOrDefault(x =>
    //     //     x.Designation.Replace(" ", "")
    //     //         .StartsWith(designation.Replace(" ", ""),
    //     //             StringComparison.OrdinalIgnoreCase));
    //     var product = _products.FirstOrDefault(x => 
    //         x.Designation.Replace(" ", "")
    //         .Equals(designation.Replace(" ", ""),
    //         StringComparison.OrdinalIgnoreCase));

    //     if (product == null)
    //     {
    //         _logger.LogWarning("Product not found: {Designation}", designation);
    //         return Task.FromResult<string?>(null);
    //     }

    //     // safe aggregation
    //     var attributes = new List<AttributeItem>();

    //     if (product.Dimensions != null) attributes.AddRange(product.Dimensions);
    //     if (product.Properties != null) attributes.AddRange(product.Properties);
    //     if (product.Performance != null) attributes.AddRange(product.Performance);
    //     if (product.Logistics != null) attributes.AddRange(product.Logistics);
    //     if (product.Specifications != null) attributes.AddRange(product.Specifications);

    //     // FIX 4: better matching (contains + ignore case)
    //     var attribute = attributes.FirstOrDefault(x =>
    //         !string.IsNullOrWhiteSpace(x.Name) &&
    //         x.Name.Contains(attributeName, StringComparison.OrdinalIgnoreCase));

    //     if (attribute == null)
    //     {
    //         _logger.LogWarning(
    //             "Attribute not found: {Attribute} for {Designation}",
    //             attributeName,
    //             designation);

    //         return Task.FromResult<string?>(null);
    //     }

    //     // FIX 5: safe output formatting
    //     var result = string.IsNullOrWhiteSpace(attribute.Unit)
    //         ? $"{attribute.Value}"
    //         : $"{attribute.Value} {attribute.Unit}";

    //     return Task.FromResult<string?>(result);
    // }

public Task<string?> GetProductJsonAsync(string designation)
    {
        if (string.IsNullOrWhiteSpace(designation))
            return Task.FromResult<string?>(null);

        var normalizedInput = Normalize(designation);

        var product = _products.FirstOrDefault(p =>
            Normalize(p.Designation) == normalizedInput);

        if (product == null)
        {
            _logger.LogWarning("Product not found: {Designation}", designation);
            return Task.FromResult<string?>(null);
        }

        // Convert full object → JSON for LLM reasoning
        var json = JsonSerializer.Serialize(product, new JsonSerializerOptions
        {
            WriteIndented = false
        });

        return Task.FromResult<string?>(json);
    }

    //helper to normalize 
    private static string Normalize(string input)
    {
        return input.Replace(" ", "")
                    .Replace("-", "")
                    .ToLowerInvariant();
    }
}