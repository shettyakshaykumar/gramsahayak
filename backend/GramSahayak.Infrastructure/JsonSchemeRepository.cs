using System.Text.Json;
using GramSahayak.Application;
using GramSahayak.Domain;

namespace GramSahayak.Infrastructure;

public sealed class JsonSchemeRepository : ISchemeRepository
{
    private readonly string _filePath;

    public JsonSchemeRepository(string contentRootPath)
    {
        _filePath = Path.Combine(contentRootPath, "Data", "schemes.json");
    }

    public async Task<IReadOnlyList<Scheme>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        if (!File.Exists(_filePath)) return [];
        await using var stream = File.OpenRead(_filePath);
        var schemes = await JsonSerializer.DeserializeAsync<List<Scheme>>(stream,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }, cancellationToken);
        return schemes ?? [];
    }

    public async Task<Scheme?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        var schemes = await GetAllAsync(cancellationToken);
        return schemes.FirstOrDefault(s => s.Id.Equals(id, StringComparison.OrdinalIgnoreCase));
    }
}
