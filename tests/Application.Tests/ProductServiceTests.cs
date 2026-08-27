using Application.DTOs;
using Application.Interfaces;
using Application.Services;
using Domain.Entities;
using Moq;

namespace Application.Tests;

public sealed class ProductServiceTests
{
    [Fact]
    public async Task Create_AddsAndSaves()
    {
        var repository = new Mock<IProductRepository>();
        var unitOfWork = new Mock<IUnitOfWork>();
        var service = new ProductService(repository.Object, unitOfWork.Object);

        var result = await service.CreateAsync(
            new CreateProductRequest("Laptop"), "test@example.com", CancellationToken.None);

        repository.Verify(x => x.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()), Times.Once);
        unitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        Assert.Equal("Laptop", result.ProductName);
    }

    [Fact]
    public async Task GetById_MapsProduct()
    {
        var repository = new Mock<IProductRepository>();
        var unitOfWork = new Mock<IUnitOfWork>();
        repository.Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Product("Phone", "test@example.com"));

        var service = new ProductService(repository.Object, unitOfWork.Object);
        var result = await service.GetByIdAsync(1, CancellationToken.None);

        Assert.Equal("Phone", result.ProductName);
    }
}
