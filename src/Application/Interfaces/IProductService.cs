using Application.DTOs;

namespace Application.Interfaces;

public interface IProductService
{
    Task<PagedResult<ProductResponse>> GetAsync(int page, int pageSize, CancellationToken ct);
    Task<ProductResponse> GetByIdAsync(int id, CancellationToken ct);
    Task<ProductResponse> CreateAsync(CreateProductRequest request, string user, CancellationToken ct);
    Task<ProductResponse> UpdateAsync(int id, UpdateProductRequest request, string user, CancellationToken ct);
    Task DeleteAsync(int id, CancellationToken ct);
}
