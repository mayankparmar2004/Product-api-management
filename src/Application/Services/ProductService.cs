using Application.DTOs;
using Application.Interfaces;
using Application.Mapping;
using Domain.Entities;
using Domain.Exceptions;

namespace Application.Services;

public sealed class ProductService(IProductRepository repository, IUnitOfWork unitOfWork) : IProductService
{
    public async Task<PagedResult<ProductResponse>> GetAsync(int page, int pageSize, CancellationToken ct)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var result = await repository.GetPagedAsync(page, pageSize, ct);
        var items = result.Items.Select(x => x.ToResponse()).ToArray();

        return new PagedResult<ProductResponse>(
            items, page, pageSize, result.TotalCount,
            (int)Math.Ceiling(result.TotalCount / (double)pageSize));
    }

    public async Task<ProductResponse> GetByIdAsync(int id, CancellationToken ct)
    {
        var product = await repository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException($"Product {id} was not found.");
        return product.ToResponse();
    }

    public async Task<ProductResponse> CreateAsync(CreateProductRequest request, string user, CancellationToken ct)
    {
        var product = new Product(request.ProductName, user);
        await repository.AddAsync(product, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return product.ToResponse();
    }

    public async Task<ProductResponse> UpdateAsync(int id, UpdateProductRequest request, string user, CancellationToken ct)
    {
        var product = await repository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException($"Product {id} was not found.");
        product.Update(request.ProductName, user);
        await unitOfWork.SaveChangesAsync(ct);
        return product.ToResponse();
    }

    public async Task DeleteAsync(int id, CancellationToken ct)
    {
        var product = await repository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException($"Product {id} was not found.");
        repository.Remove(product);
        await unitOfWork.SaveChangesAsync(ct);
    }
}
