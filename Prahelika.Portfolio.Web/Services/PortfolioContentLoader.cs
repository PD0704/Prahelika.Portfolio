using System.Text.Json;
using System.Text.Json.Serialization;
using Prahelika.Portfolio.Web.Models;

namespace Prahelika.Portfolio.Web.Services;

/// <summary>Thrown when portfolio.json is missing or doesn't match the content model.</summary>
public sealed class PortfolioContentException(string message, Exception? inner = null)
    : Exception(message, inner);

/// <summary>Reads portfolio.json into a PortfolioContent.</summary>
public static class PortfolioContentLoader
{
    /// <summary>JSON rules shared by the site and the tests.</summary>
    public static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) },
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true,
        ReadCommentHandling = JsonCommentHandling.Skip,   // lets you write // notes in the file
        AllowTrailingCommas = true
    };

    public static PortfolioContent Load(string path)
    {
        if (!File.Exists(path))
        {
            throw new PortfolioContentException($"Portfolio content file not found: {path}");
        }

        try
        {
            var json = File.ReadAllText(path);

            return JsonSerializer.Deserialize<PortfolioContent>(json, JsonOptions)
                ?? throw new PortfolioContentException($"Portfolio content file is empty: {path}");
        }
        catch (JsonException ex)
        {
            throw new PortfolioContentException(
                $"Portfolio content file doesn't match the content model: {path}. {ex.Message}", ex);
        }
    }
}