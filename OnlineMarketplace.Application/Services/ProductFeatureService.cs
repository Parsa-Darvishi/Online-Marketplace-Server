using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using OnlineMarketplace.Application.DTOs;
using OnlineMarketplace.Application.Helper;
using OnlineMarketplace.Application.Inputs;
using OnlineMarketplace.Application.Interfaces;
using OnlineMarketplace.DataAccess.Interfaces;
using OnlineMarketplace.Domain.DBModels;
using OnlineMarketplace.Helpers.Errors;
using OnlineMarketplace.Helpers.Source;

namespace OnlineMarketplace.Application.Services;

public class ProductFeatureService(
    IGenericRepository<ProductFeature> productFeatureRepository,
    IGenericRepository<Product> productRepository,
    IGenericRepository<Feature> featureRepository,
    IMapper mapper) : IProductFeatureService
{
    //public async Task AddAsync(CreateNewProductFeatureInput input, CancellationToken ct)
    //{
    //    if (string.IsNullOrWhiteSpace(input.Value))
    //        throw new InvalidStringTypeException(input.Value);

    //    if (!await productRepository.GetAll().Where(x => x.Id == input.ProductId).AnyAsync(ct))
    //        throw new DependedObjectsNotFoundException(nameof(ProductFeature), nameof(Product));

    //    var dto = mapper.Map<ProductFeatureDTO>(input);
    //    var entity = mapper.Map<ProductFeature>(dto);
    //    await productFeatureRepository.AddAsync(entity, ct);
    //    try 
    //    {
    //        await productFeatureRepository.SaveChangesAsync(ct);
    //    }
    //    catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx
    //                                         && sqlEx.Number == 547)
    //    {
    //        var userMessage = SqlExceptionHelper.ParseUniqueIndexError(sqlEx);

    //        throw new UniqueIndexValidationException(entityName: nameof(TagDTO), propertyName: userMessage);

    //        throw new RestrictedDeleteException(nameof(ProductFeatureDTO), nameof(ProductDTO));
    //    }
    //}
    public async Task AddAsync(CreateNewProductFeatureInput input, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(input.Value))
            throw new InvalidStringTypeException(input.Value);

        input.Value = input.Value.TrimAll();

        var productExists = await productRepository.GetAll()
            .AnyAsync(x => x.Id == input.ProductId, ct);
        if (!productExists)
            throw new DependedObjectsNotFoundException(nameof(ProductFeature), nameof(Product));

        var featureExists = await featureRepository.GetAll()
            .AnyAsync(x => x.Id == input.FeatureId, ct);
        if (!featureExists)
            throw new DependedObjectsNotFoundException(nameof(ProductFeature), nameof(Feature));

        var dto = mapper.Map<ProductFeatureDTO>(input);
        var entity = mapper.Map<ProductFeature>(dto);

        await productFeatureRepository.AddAsync(entity, ct);

        try
        {
            await productFeatureRepository.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx)
        {
            switch (sqlEx.Number)
            {
                case 547: // FK conflict
                    throw new DependedObjectsNotFoundException(nameof(ProductFeature), "Foreign Key Constraint");

                case 2601: // Duplicate key
                case 2627: // Unique constraint
                    var userMessage = SqlExceptionHelper.ParseUniqueIndexError(sqlEx);
                    throw new UniqueIndexValidationException(nameof(ProductFeature), userMessage);

                default:
                    throw new Exception("خطای دیتابیس: " + sqlEx.Message, ex);
            }
        }

         
    }

    public IQueryable<ProductFeatureDTO> GetAll()
         => productFeatureRepository.GetAll<ProductFeatureDTO>();

    public IQueryable<ProductFeatureDTO> GetById(int id)
        => productFeatureRepository.GetAll()
        .Where(x => x.Id == id)
        .ProjectTo<ProductFeatureDTO>(mapper.ConfigurationProvider);

    public async Task<int> UpdateAsync(UpdateProductFeatureInput input, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(input.Value))
            throw new InvalidStringTypeException(input.Value);

        if (!await productFeatureRepository.GetAll()
            .Where(x => x.Id == input.Id).AnyAsync(ct))
            throw new NotFoundException(nameof(ProductFeature), input.Id);

        if (!await productRepository.GetAll()
            .Where(x => x.Id == input.ProductId).AnyAsync(ct))
            throw new DependedObjectsNotFoundException(nameof(ProductFeature), nameof(Product));

        input.Value = input.Value.TrimAll();

        var dto = mapper.Map<ProductFeatureDTO>(input);
        var entity = mapper.Map<ProductFeature>(dto);

        productFeatureRepository.Update(entity);
        try
        {
            await productFeatureRepository.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx &&
                                  (sqlEx.Number == 2601 || sqlEx.Number == 2627))
        {
            var userMessage = SqlExceptionHelper.ParseUniqueIndexError(sqlEx);

            throw new UniqueIndexValidationException(entityName: nameof(TagDTO), propertyName: userMessage);
        }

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
