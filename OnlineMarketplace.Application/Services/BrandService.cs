
using OnlineMarketplace.Application.DTOs;
using OnlineMarketplace.Application.Inputs;
using OnlineMarketplace.Application.Interfaces;
using OnlineMarketplace.Domain.DBModels;

namespace OnlineMarketplace.Application.Services;

public class BrandService : IBrand
{
    private readonly List<Brand> _brands = new()
    {
        new Brand { Id = 1, Name = "Samsung", CreateAt = DateTime.Now.AddYears(-5), UpdateAt = DateTime.Now.AddMonths(-1) },
        new Brand { Id = 2, Name = "Apple", CreateAt = DateTime.Now.AddYears(-4), UpdateAt = DateTime.Now.AddMonths(-2) },
        new Brand { Id = 3, Name = "LG", CreateAt = DateTime.Now.AddYears(-6), UpdateAt = DateTime.Now.AddMonths(-3) },
        new Brand { Id = 4, Name = "Sony", CreateAt = DateTime.Now.AddYears(-7), UpdateAt = DateTime.Now.AddMonths(-1) }
    };
    public Task AddAsync(CreateNewBrandInput input, CancellationToken ct)
    {
        if (input == null) throw new ArgumentNullException(nameof(input));

        var dto = new BrandDTO
        {
            BrandId = _brands.Count + 1,
            Name = input.Name,
            CreateAt = input.CreateAt,
            UpdateAt = input.UpdateAt
        };

        var entity = new Brand
        {
            Id = dto.BrandId,
            Name = dto.Name,
            CreateAt = dto.CreateAt,
            UpdateAt = dto.UpdateAt
        };

        _brands.Add(entity);
        return Task.CompletedTask;
    }

    public Task<int> DeleteAsync(int id, CancellationToken ct)
    {
        var entity = _brands.FirstOrDefault(b => b.Id == id);
        if (entity == null) return Task.FromResult(0);

        _brands.Remove(entity);
        return Task.FromResult(1);
    }

    public IQueryable<BrandDTO> GetAll()
    {
        var dtos = _brands.Select(b => new BrandDTO
        {
            BrandId = b.Id,
            Name = b.Name,
            CreateAt = b.CreateAt,
            UpdateAt = b.UpdateAt
        });

        return dtos.AsQueryable();
    }

    public IQueryable<BrandDTO> GetById(int id)
    {
        var dtos = _brands
            .Where(b => b.Id == id)
            .Select(b => new BrandDTO
            {
                BrandId = b.Id,
                Name = b.Name,
                CreateAt = b.CreateAt,
                UpdateAt = b.UpdateAt
            });

        return dtos.AsQueryable();
    }

    public Task<int> UpdateAsync(UpdateBrandInput input, CancellationToken ct)
    {
        if (input == null) throw new ArgumentNullException(nameof(input));

        var entity = _brands.FirstOrDefault(b => b.Id == input.BrandId);
        if (entity == null) return Task.FromResult(0);

        // Input -> DTO
        var dto = new BrandDTO
        {
            BrandId = input.BrandId,
            Name = input.Name,
            CreateAt = input.CreateAt,
            UpdateAt = input.UpdateAt
        };

        // DTO -> Entity
        entity.Name = dto.Name;
        entity.CreateAt = dto.CreateAt;
        entity.UpdateAt = dto.UpdateAt;

        return Task.FromResult(1);
    }
}
