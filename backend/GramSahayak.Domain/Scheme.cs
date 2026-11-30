namespace GramSahayak.Domain;

public sealed class Scheme
{
    public string Id { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string Category { get; init; } = string.Empty;
    public string GovernmentLevel { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public IReadOnlyList<string> EligibilityCriteria { get; init; } = [];
    public IReadOnlyList<string> Benefits { get; init; } = [];
    public IReadOnlyList<string> RequiredDocuments { get; init; } = [];
    public IReadOnlyList<string> ApplicationProcedure { get; init; } = [];
    public string OfficialInformationUrl { get; init; } = string.Empty;
    public string LastVerifiedDate { get; init; } = string.Empty;
    public string VerificationStatus { get; init; } = "Illustrative demo content";
}
