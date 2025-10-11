using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using OnlineMarketplace.Application.DTOs;
using OnlineMarketplace.Application.Inputs;
using OnlineMarketplace.Application.Interfaces;
using OnlineMarketplace.DataAccess.Interfaces;
using OnlineMarketplace.Domain.DBModels;
using OnlineMarketplace.Helpers.Errors;

namespace OnlineMarketplace.Application.Services;

public class ProductFeatureService(
    IGenericRepository<ProductFeature> productFeatureRepository,
    IGenericRepository<Product> productRepository,
    IMapper mapper) : IProductFeatureService
{
    public async Task AddAsync(CreateNewProductFeatureInput input, CancellationToken ct)
    {
        //if (string.IsNullOrWhiteSpace(input.Name))
        //    throw new InvalidNameException();
        if (string.IsNullOrWhiteSpace(input.Value))
            throw new InvalidStringTypeException(input.Value);

        if (!await productRepository.GetAll().Where(x => x.Id == input.ProductId).AnyAsync(ct))
            throw new DependedObjectsNotFoundException(nameof(ProductFeature), nameof(Product));

        var dto = mapper.Map<ProductFeatureDTO>(input);
        var entity = mapper.Map<ProductFeature>(dto);
        await productFeatureRepository.AddAsync(entity, ct);
        await productFeatureRepository.SaveChangesAsync(ct);
    }

    public IQueryable<ProductFeatureDTO> GetAll()
         => productFeatureRepository.GetAll<ProductFeatureDTO>();


    public IQueryable<ProductFeatureDTO> GetById(int id)
        => productFeatureRepository.GetAll()
        .Where(x => x.Id == id)
        .ProjectTo<ProductFeatureDTO>(mapper.ConfigurationProvider);

    public async Task<int> UpdateAsync(UpdateProductFeatureInput input, CancellationToken ct)
    {
        //if (string.IsNullOrWhiteSpace(input.Name))
        //    throw new InvalidNameException();
        if (string.IsNullOrWhiteSpace(input.Value))
            throw new InvalidStringTypeException(input.Value);

        if (!await productFeatureRepository.GetAll()
            .Where(x => x.Id == input.Id).AnyAsync(ct))
            throw new NotFoundException(nameof(ProductFeature), input.Id);

        if (!await productRepository.GetAll()
            .Where(x => x.Id == input.ProductId).AnyAsync(ct))
            throw new DependedObjectsNotFoundException(nameof(ProductFeature), nameof(Product));

        var dto = mapper.Map<ProductFeatureDTO>(input);
        var entity = mapper.Map<ProductFeature>(dto);

        productFeatureRepository.Update(entity);
        await productFeatureRepository.SaveChangesAsync(ct);

        return input.Id;
    }

    public async Task<int> DeleteAsync(int id, CancellationToken ct)
    {
        var entity = await productFeatureRepository.GetAll()
            .Where(x => x.Id == id).FirstOrDefaultAsync(ct);

        if (entity is null)
            throw new NotFoundException(nameof(ProductFeature), id);

        productFeatureRepository.Delete(entity);
        return id;
    }
}
