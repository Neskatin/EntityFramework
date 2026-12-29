using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SecureHive.EntityFramework.Abstractions;
using SecureHive.EntityFramework.Extensions;

namespace SecureHive.EntityFramework.Test.Extensions;

public sealed class ModelBuilderExtensionsTests
{
    [Fact]
    public async Task UseDateTimeKindUtc_DateTimeProperties_ReturnsUtcKind()
    {
        // Arrange
        var cancellationToken = TestContext.Current.CancellationToken;
        var timestamp = new DateTime(2026, 1, 2, 3, 4, 5, DateTimeKind.Utc);
        await using var context = await CreateContextAsync(modelBuilder => modelBuilder.UseDateTimeKindUtc());
        context.Add(new Document { Id = 1, CreatedAt = timestamp, UpdatedAt = timestamp });
        await context.SaveChangesAsync(cancellationToken);
        context.ChangeTracker.Clear();

        // Act
        var document = await context.Set<Document>().SingleAsync(cancellationToken);

        // Assert
        Assert.Equal(timestamp, document.CreatedAt);
        Assert.Equal(DateTimeKind.Utc, document.CreatedAt.Kind);
        Assert.Equal(timestamp, document.UpdatedAt);
        Assert.Equal(DateTimeKind.Utc, document.UpdatedAt!.Value.Kind);
    }

    [Fact]
    public async Task UseDateTimeKindUtc_NullDateTime_ReturnsNull()
    {
        // Arrange
        var cancellationToken = TestContext.Current.CancellationToken;
        await using var context = await CreateContextAsync(modelBuilder => modelBuilder.UseDateTimeKindUtc());
        context.Add(new Document { Id = 1 });
        await context.SaveChangesAsync(cancellationToken);
        context.ChangeTracker.Clear();

        // Act
        var document = await context.Set<Document>().SingleAsync(cancellationToken);

        // Assert
        Assert.Null(document.UpdatedAt);
    }

    [Fact]
    public async Task SetQueryFilter_InterfaceFilter_ExcludesFilteredEntities()
    {
        // Arrange
        await using var context = await CreateContextAsync(
            modelBuilder => modelBuilder.SetQueryFilter<ISoftDelete>("SoftDelete", x => x.DeletedAt == null)
        );
        await SeedAsync(context);

        // Act
        var documentIds = await GetIdsAsync(context.Set<Document>());
        var unfilteredIds = await GetIdsAsync(context.Set<Document>().IgnoreQueryFilters(["SoftDelete"]));
        var tagCount = await context.Set<Tag>().CountAsync(TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal([1, 3], documentIds);
        Assert.Equal([1, 2, 3, 4], unfilteredIds);
        Assert.Equal(1, tagCount);
    }

    [Fact]
    public async Task SetQueryFilter_ConcreteTypeFilter_ExcludesFilteredEntities()
    {
        // Arrange
        await using var context = await CreateContextAsync(
            modelBuilder => modelBuilder.SetQueryFilter<Document>("SoftDelete", x => x.DeletedAt == null)
        );
        await SeedAsync(context);

        // Act
        var documentIds = await GetIdsAsync(context.Set<Document>());

        // Assert
        Assert.Equal([1, 3], documentIds);
    }

    [Fact]
    public async Task SetQueryFilter_DerivedEntity_InheritsRootFilter()
    {
        // Arrange
        await using var context = await CreateContextAsync(
            modelBuilder => modelBuilder.SetQueryFilter<ISoftDelete>("SoftDelete", x => x.DeletedAt == null)
        );
        await SeedAsync(context);

        // Act
        var invoiceIds = await GetIdsAsync(context.Set<Invoice>());

        // Assert
        Assert.Equal([3], invoiceIds);
    }

    private static Task<List<int>> GetIdsAsync(IQueryable<Document> documents) =>
        documents.Select(x => x.Id).Order().ToListAsync(TestContext.Current.CancellationToken);

    private static async Task SeedAsync(TestDbContext context)
    {
        context.AddRange(
            new Document { Id = 1 },
            new Document { Id = 2, DeletedAt = DateTimeOffset.UnixEpoch },
            new Invoice { Id = 3 },
            new Invoice { Id = 4, DeletedAt = DateTimeOffset.UnixEpoch },
            new Tag { Id = 1 }
        );
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);
        context.ChangeTracker.Clear();
    }

    private static async Task<TestDbContext> CreateContextAsync(Action<ModelBuilder> configure)
    {
        var context = new TestDbContext(configure);
        await context.Database.OpenConnectionAsync(TestContext.Current.CancellationToken);
        await context.Database.EnsureCreatedAsync(TestContext.Current.CancellationToken);

        return context;
    }

    // A context type caches its model, so service provider caching is disabled to build one model per test.
    private sealed class TestDbContext(Action<ModelBuilder> configure) : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) =>
            optionsBuilder
                .UseSqlite(new SqliteConnectionStringBuilder { DataSource = ":memory:" }.ConnectionString)
                .EnableServiceProviderCaching(false);

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Document>();
            modelBuilder.Entity<Invoice>();
            modelBuilder.Entity<Tag>();
            configure(modelBuilder);
        }
    }

    private class Document : ISoftDelete
    {
        public int Id { get; init; }
        public DateTime CreatedAt { get; init; }
        public DateTime? UpdatedAt { get; init; }
        public DateTimeOffset? DeletedAt { get; set; }
    }

    private sealed class Invoice : Document;

    private sealed class Tag
    {
        public int Id { get; init; }
    }
}
