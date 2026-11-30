namespace GramSahayak.Application;

public sealed record ConversationRequestDto(string Message, string Language, string? ConversationId, Dictionary<string, string>? Context);

public sealed record ConversationResponseDto(
    string AssistantResponse,
    string ConversationId,
    string? FollowUpQuestion,
    IReadOnlyList<string> SuggestedNextActions,
    string ResponseLanguage,
    IReadOnlyList<string>? RelatedSchemeIds = null);
