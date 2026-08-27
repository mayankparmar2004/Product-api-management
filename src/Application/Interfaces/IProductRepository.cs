using Domain.Entities;

namespace Application.Interfaces;

public interface IProductRepository
{
    Task<(IReadOnlyCollection<Product> Items, int TotalCount)> GetPagedAsync(int page, int pageSize, CancellationToken ct);
    Task<Product?> GetByIdAsync(int id, CancellationToken ct);
    Task AddAsync(Product product, CancellationToken ct);
    void Remove(Product product);
}
