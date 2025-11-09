using OnlineMarketplace.Application.DTOs;
using OnlineMarketplace.Application.Inputs;
using OnlineMarketplace.Application.Interfaces;
using OnlineMarketplace.Domain.DBModels;
using OnlineMarketplace.Helpers.Errors;

namespace OnlineMarketplace.Application.Services;

public class ProductImageService : IProductImageService
{
    private readonly List<ProductImage> _productImages = new()
{
    new ProductImage { ProductId = 1, ImageId = 1, ImageUrl = "https://example.com/images/laptop1.jpg", IsPrimary = true },
    new ProductImage { ProductId = 1, ImageId = 2, ImageUrl = "https://example.com/images/laptop2.jpg", IsPrimary = false },
    new ProductImage { ProductId = 2, ImageId = 3, ImageUrl = "https://example.com/images/shirt1.jpg", IsPrimary = true },
    new ProductImage { ProductId = 3, ImageId = 4, ImageUrl = "https://example.com/images/smartphone1.jpg", IsPrimary = true }
};

    public Task AddAsync(CreateNewProductImageInput input, CancellationToken ct)
    {
        if (input == null) throw new ArgumentNullException(nameof(input));

        var dto = new ProductImageDTO
        {
            ImageId = input.ImageId,
            ProductId = input.ProductId,
            ImageUrl = input.ImageUrl,
            IsPrimary = input.IsPrimary
        };

        var entity = new ProductImage
        {
            ImageId = dto.ImageId,
            ProductId = dto.ProductId,
            ImageUrl = dto.ImageUrl,
            IsPrimary = dto.IsPrimary
        };

        _productImages.Add(entity);

        return Task.CompletedTask;
    }

    public Task<int> DeleteAsync(int id, CancellationToken ct)
    {
        var entity = _productImages.FirstOrDefault(p => p.ImageId == id);
        if (entity == null) throw new DeleteConflictException(nameof(ProductImage),id);

        _productImages.Remove(entity);
        return Task.FromResult(1);
    }

    public IQueryable<ProductImageDTO> GetAll()
    {
        var dtos = _productImages.Select(p => new ProductImageDTO
        {
            ImageId = p.ImageId,
            ProductId = p.ProductId,
            ImageUrl = p.ImageUrl,
            IsPrimary = p.IsPrimary
        });

        return dtos.AsQueryable();
    }

    public IQueryable<ProductImageDTO> GetById(int id)
    {
        var dtos = _productImages
            .Where(p => p.ImageId == id)
            .Select(p => new ProductImageDTO
            {
                ImageId = p.ImageId,
                ProductId = p.ProductId,
                ImageUrl = p.ImageUrl,
                IsPrimary = p.IsPrimary
            });

        return dtos.AsQueryable();
    }

    public Task<int> UpdateAsync(UpdateProductImageInput input, CancellationToken ct)
    {
        if (input == null) throw new ArgumentNullException(nameof(input));

        var entity = _productImages.FirstOrDefault(p => p.ImageId == input.ImageId);
        if (entity == null) return Task.FromResult(0);

        var dto = new ProductImageDTO
        {
            ImageId = input.ImageId,
            ProductId = input.ProductId,
            ImageUrl = input.ImageUrl,
            IsPrimary = input.IsPrimary
        };

        entity.ProductId = dto.ProductId;
        entity.ImageUrl = dto.ImageUrl;
        entity.IsPrimary = dto.IsPrimary;

        return Task.FromResult(1);
    }
}
