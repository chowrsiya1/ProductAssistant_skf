using System.Text.Json.Serialization;

namespace ProductAssistant.Domain.Entities;

public class ProductDocument
{
    [JsonPropertyName("taxonomy")]
    public string Taxonomy { get; set; } = string.Empty;

    [JsonPropertyName("designation")]
    public string Designation { get; set; } = string.Empty;

    [JsonPropertyName("short_description")]
    public string ShortDescription { get; set; } = string.Empty;

    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;

    [JsonPropertyName("category")]
    public string Category { get; set; } = string.Empty;

    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonPropertyName("benefits")]
    public string Benefits { get; set; } = string.Empty;

    [JsonPropertyName("system")]
    public string System { get; set; } = string.Empty;

    [JsonPropertyName("language")]
    public string Language { get; set; } = string.Empty;

    [JsonPropertyName("source")]
    public string Source { get; set; } = string.Empty;

    [JsonPropertyName("dimensions")]
    public List<AttributeItem> Dimensions { get; set; } = [];

    [JsonPropertyName("properties")]
    public List<AttributeItem> Properties { get; set; } = [];

    [JsonPropertyName("performance")]
    public List<AttributeItem> Performance { get; set; } = [];

    [JsonPropertyName("logistics")]
    public List<AttributeItem> Logistics { get; set; } = [];

    [JsonPropertyName("specifications")]
    public List<AttributeItem> Specifications { get; set; } = [];

    [JsonPropertyName("article_numbers")]
    public List<string> ArticleNumbers { get; set; } = [];

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("source_tag")]
    public string SourceTag { get; set; } = string.Empty;

    [JsonPropertyName("_rid")]
    public string Rid { get; set; } = string.Empty;

    [JsonPropertyName("_self")]
    public string Self { get; set; } = string.Empty;

    [JsonPropertyName("_etag")]
    public string Etag { get; set; } = string.Empty;

    [JsonPropertyName("_attachments")]
    public string Attachments { get; set; } = string.Empty;

    [JsonPropertyName("_ts")]
    public long Ts { get; set; }
}