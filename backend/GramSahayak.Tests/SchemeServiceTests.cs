using GramSahayak.Application;
using GramSahayak.Domain;

namespace GramSahayak.Tests;

public sealed class SchemeServiceTests
{
    [Fact]
    public async Task GetSchemeAsync_ReturnsMatchingScheme()
    {
        var repository = new TestRepository();
        var service = new SchemeService(repository);

        var scheme = await service.GetSchemeAsync("GS-HOUSING-DEMO-001");

        Assert.NotNull(scheme);
        Assert.Equal("Housing assistance", scheme!.Category);
    }

    private sealed class TestRepository : ISchemeRepository
    {
        public Task<IReadOnlyList<Scheme>> GetAllAsync(CancellationToken cancellationToken = default)
            => Task.FromResult<IReadOnlyList<Scheme>>([new Scheme { Id = "GS-HOUSING-DEMO-001", Category = "Housing assistance" }]);

        public Task<Scheme?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
            => Task.FromResult<Scheme?>(new Scheme { Id = id, Category = "Housing assistance" });
    }
}
