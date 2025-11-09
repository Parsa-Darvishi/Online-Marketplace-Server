using OnlineMarketplace.Application.DTOs;
using OnlineMarketplace.Application.Inputs;
using OnlineMarketplace.Application.Interfaces;
using OnlineMarketplace.Domain.DBModels;
using OnlineMarketplace.Helpers.Errors;

namespace OnlineMarketplace.Application.Services;

public class ProductDetailsService : IProductDetailsService
{
    private readonly List<ProductDetails> _details = new()
    {
        new ProductDetails { DetailId = 1, ProductId = 1, Manufacture = "Samsung", UnitId = 1, ManufactureCityId = 10, ManufactureProvinceId = 100, OriginCountry = "South Korea", ManufactureDate = DateTime.Now.AddYears(-1), ModelNumber = DateTime.Now.AddYears(-1), Price = 1500, Status = "Available", Warranty = "12 Months", CreatedAt = DateTime.Now.AddMonths(-6), UpdateAt = DateTime.Now },
        new ProductDetails { DetailId = 2, ProductId = 2, Manufacture = "LG", UnitId = 2, ManufactureCityId = 20, ManufactureProvinceId = 200, OriginCountry = "South Korea", ManufactureDate = DateTime.Now.AddYears(-2), ModelNumber = DateTime.Now.AddYears(-2), Price = 800, Status = "Available", Warranty = "24 Months", CreatedAt = DateTime.Now.AddMonths(-10), UpdateAt = DateTime.Now },
        new ProductDetails { DetailId = 3, ProductId = 3, Manufacture = "Apple", UnitId = 1, ManufactureCityId = 30, ManufactureProvinceId = 300, OriginCountry = "USA", ManufactureDate = DateTime.Now.AddYears(-1), ModelNumber = DateTime.Now.AddYears(-1), Price = 1200, Status = "OutOfStock", Warranty = "12 Months", CreatedAt = DateTime.Now.AddMonths(-8), UpdateAt = DateTime.Now },
        new ProductDetails { DetailId = 4, ProductId = 4, Manufacture = "Sony", UnitId = 2, ManufactureCityId = 40, ManufactureProvinceId = 400, OriginCountry = "Japan", ManufactureDate = DateTime.Now.AddYears(-3), ModelNumber = DateTime.Now.AddYears(-3), Price = 2000, Status = "Available", Warranty = "36 Months", CreatedAt = DateTime.Now.AddMonths(-12), UpdateAt = DateTime.Now }
    };

    public Task AddAsync(CreateNewProductDetailsInput input, CancellationToken ct)
    {
        if (input == null) throw new ArgumentNullException(nameof(input));

        var dto = new ProductDetailDTO
        {
            DetailId = input.DetailId,
            ProductId = input.ProductId,
            Manufacture = input.Manufacture,
            UnitId = input.UnitId,
            ManufactureCityId = input.ManufactureCityId,
            ManufactureProvinceId = input.ManufactureProvinceId,
            OriginCountry = input.OriginCountry,
            ManufactureDate = input.ManufactureDate,
            ModelNumber = input.ModelNumber,
            Price = input.Price,
            Status = input.Status,
            Warranty = input.Warranty,
            CreatedAt = input.CreatedAt,
            UpdateAt = input.UpdateAt
        };

        var entity = new ProductDetails
        {
            DetailId = dto.DetailId,
            ProductId = dto.ProductId,
            Manufacture = dto.Manufacture,
            UnitId = dto.UnitId,
            ManufactureCityId = dto.ManufactureCityId,
            ManufactureProvinceId = dto.ManufactureProvinceId,
            OriginCountry = dto.OriginCountry,
            ManufactureDate = dto.ManufactureDate,
            ModelNumber = dto.ModelNumber,
            Price = dto.Price,
            Status = dto.Status.ToString(),
            Warranty = dto.Warranty,
            CreatedAt = dto.CreatedAt,
            UpdateAt = dto.UpdateAt
        };

        _details.Add(entity);
        return Task.CompletedTask;
    }

    public Task<int> DeleteAsync(int id, CancellationToken ct)
    {
        var entity = _details.FirstOrDefault(d => d.DetailId == id);
        if (entity == null) throw new DeleteConflictException(nameof(entity),id);

        _details.Remove(entity);
        return Task.FromResult(1);
    }

    public IQueryable<ProductDetailDTO> GetAll()
    {
        var dtos = _details.Select(d => new ProductDetailDTO
        {
            DetailId = d.DetailId,
            ProductId = d.ProductId,
            Manufacture = d.Manufacture,
            UnitId = d.UnitId,
            ManufactureCityId = d.ManufactureCityId,
            ManufactureProvinceId = d.ManufactureProvinceId,
            OriginCountry = d.OriginCountry,
            ManufactureDate = d.ManufactureDate,
            ModelNumber = d.ModelNumber,
            Price = d.Price,
            Status = d.Status,
            Warranty = d.Warranty,
            CreatedAt = d.CreatedAt,
            UpdateAt = d.UpdateAt
        });


        return dtos.AsQueryable();
    }

    public IQueryable<ProductDetailDTO> GetById(int id)
    {
        var dtos = _details
                   .Where(d => d.DetailId == id)
                   .Select(d => new ProductDetailDTO
                   {
                       DetailId = d.DetailId,
                       ProductId = d.ProductId,
                       Manufacture = d.Manufacture,
                       UnitId = d.UnitId,
                       ManufactureCityId = d.ManufactureCityId,
                       ManufactureProvinceId = d.ManufactureProvinceId,
                       OriginCountry = d.OriginCountry,
                       ManufactureDate = d.ManufactureDate,
                       ModelNumber = d.ModelNumber,
                       Price = d.Price,
                       Status = d.Status,
                       Warranty = d.Warranty,
                       CreatedAt = d.CreatedAt,
                       UpdateAt = d.UpdateAt
                   });

        return dtos.AsQueryable();
    }

    public Task<int> UpdateAsync(UpdateProductDetailsInput input, CancellationToken ct)
    {
        if (input == null) throw new ArgumentNullException(nameof(input));

        var entity = _details.FirstOrDefault(d => d.DetailId == input.DetailId);
        if (entity == null) return Task.FromResult(0);

        var dto = new ProductDetailDTO
        {
            DetailId = input.DetailId,
            ProductId = input.ProductId,
            Manufacture = input.Manufacture,
            UnitId = input.UnitId,
            ManufactureCityId = input.ManufactureCityId,
            ManufactureProvinceId = input.ManufactureProvinceId,
            OriginCountry = input.OriginCountry,
            ManufactureDate = input.ManufactureDate,
            ModelNumber = input.ModelNumber,
            Price = input.Price,
            Status = input.Status,
            Warranty = input.Warranty,
            CreatedAt = input.CreatedAt,
            UpdateAt = input.UpdateAt
        };

        entity.ProductId = dto.ProductId;
        entity.Manufacture = dto.Manufacture;
        entity.UnitId = dto.UnitId;
        entity.ManufactureCityId = dto.ManufactureCityId;
        entity.ManufactureProvinceId = dto.ManufactureProvinceId;
        entity.OriginCountry = dto.OriginCountry;
        entity.ManufactureDate = dto.ManufactureDate;
        entity.ModelNumber = dto.ModelNumber;
        entity.Price = dto.Price;
        entity.Status = dto.Status.ToString();
        entity.Warranty = dto.Warranty;
        entity.CreatedAt = dto.CreatedAt;
        entity.UpdateAt = dto.UpdateAt;

        return Task.FromResult(1);
    }
}
