using Application.DTOs;
using Application.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Asp.Versioning;

namespace API.Controllers;

[ApiController]
[Authorize]
[Route("api/v{version:apiVersion}/products")]
[ApiVersion("1.0")]
public sealed class ProductsController(
    IProductService service,
    IValidator<CreateProductRequest> createValidator,
    IValidator<UpdateProductRequest> updateValidator) : ControllerBase
{
    [HttpGet]
    public Task<PagedResult<ProductResponse>> Get(
        int page = 1, int pageSize = 10, CancellationToken ct = default) =>
        service.GetAsync(page, pageSize, ct);

    [HttpGet("{id:int}")]
    public Task<ProductResponse> GetById(int id, CancellationToken ct) =>
        service.GetByIdAsync(id, ct);

    [HttpPost]
    public async Task<ActionResult<ProductResponse>> Create(
        CreateProductRequest request, CancellationToken ct)
    {
        await createValidator.ValidateAndThrowAsync(request, ct);
        var user = User.Identity?.Name ?? "system";
        var result = await service.CreateAsync(request, user, ct);
        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id, version = "1.0" },
            result);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ProductResponse>> Update(
        int id, UpdateProductRequest request, CancellationToken ct)
    {
        await updateValidator.ValidateAndThrowAsync(request, ct);
        var user = User.Identity?.Name ?? "system";
        return Ok(await service.UpdateAsync(id, request, user, ct));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await service.DeleteAsync(id, ct);
        return NoContent();
    }
}
