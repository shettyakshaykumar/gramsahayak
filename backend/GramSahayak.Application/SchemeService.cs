using GramSahayak.Domain;

namespace GramSahayak.Application;

public sealed class SchemeService(ISchemeRepository repository) : ISchemeService
{
    public Task<IReadOnlyList<Scheme>> GetSchemesAsync(CancellationToken cancellationToken = default)
        => repository.GetAllAsync(cancellationToken);

    public Task<Scheme?> GetSchemeAsync(string id, CancellationToken cancellationToken = default)
        => repository.GetByIdAsync(id, cancellationToken);
}
