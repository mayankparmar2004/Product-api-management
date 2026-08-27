using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Data.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Tests;

public sealed class RepositoryTests
{
    [Fact]
    public async Task GetPaged_ReturnsCorrectCountAndPage()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using var db = new ApplicationDbContext(options);
        db.Products.AddRange(
            new Product("A", "test"),
            new Product("B", "test"));
        await db.SaveChangesAsync();

        var repository = new ProductRepository(db);
        var result = await repository.GetPagedAsync(1, 1, CancellationToken.None);

        Assert.Equal(2, result.TotalCount);
        Assert.Single(result.Items);
    }
}
