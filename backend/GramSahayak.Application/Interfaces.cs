using GramSahayak.Domain;

namespace GramSahayak.Application;

public interface ISchemeRepository
{
    Task<IReadOnlyList<Scheme>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Scheme?> GetByIdAsync(string id, CancellationToken cancellationToken = default);
}

public interface ISchemeService
{
    Task<IReadOnlyList<Scheme>> GetSchemesAsync(CancellationToken cancellationToken = default);
    Task<Scheme?> GetSchemeAsync(string id, CancellationToken cancellationToken = default);
}

public interface IAIConversationService
{
    Task<ConversationResponseDto> RespondAsync(ConversationRequestDto request, CancellationToken cancellationToken = default);
}
