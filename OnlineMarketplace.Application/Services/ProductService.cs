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
using System.Text.RegularExpressions;
using Tag = OnlineMarketplace.Domain.DBModels.Tag;

namespace OnlineMarketplace.Application.Services;

public class ProductService(
    IMapper mapper,
    IGenericRepository<Product> productRepository,
    IGenericRepository<Tag> tagRepository,
    IImageStorageService imageService) : IProductService
{
    public async Task AddAsync(CreateNewProductInput input, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(input.Title))
            throw new InvalidStringTypeException(input.Title);
        if (string.IsNullOrWhiteSpace(input.Description))
            throw new InvalidStringTypeException(input.Title);

        if (input.ImageAddresses.Count < 1)
            throw new Exception();

        var dto = mapper.Map<ProductDTO>(input);

        dto.Slug = SlugHelper.GenerateSlug(name: dto.Title);


        if (imageService.GetFilePath(input.ThumbnailAddress) is null)
            throw new DependedObjectsNotFoundException(nameof(Product), nameof(dto.ThumbnailAddress));

        foreach (var image in input.ImageAddresses)
        {
            if (imageService.GetFilePath(image) is null)
                throw new DependedObjectsNotFoundException(nameof(Product), nameof(dto.ImageAddresses));
        }

        var entity = mapper.Map<Product>(dto);

        var tags = await tagRepository.GetAll()
            .AsTracking()
            .Where(x => input.TagIds.Contains(x.Id))
            .ToListAsync(ct);


        entity.Tags = tags;

        if (entity.Tags.Count < input.TagIds.Count)
            throw new DependedObjectsNotFoundException(nameof(Product), nameof(Tag));

        await productRepository.AddAsync(entity, ct);


        try
        {
            await productRepository.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx && sqlEx.Number == 547)
        {
            imageService.DeleteImage(dto.ThumbnailAddress);
            var dependedObject = "Unknown";
            if (sqlEx.Message.Contains("Unit"))
                dependedObject = "Unit";
            else if (sqlEx.Message.Contains("Color"))
                dependedObject = "Color";
            else if (sqlEx.Message.Contains("Category"))
                dependedObject = "ProductCategory";
            throw new DependedObjectsNotFoundException(nameof(Product), dependedObject);

        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx &&
        (sqlEx.Number == 2601 || sqlEx.Number == 2627))
        {
            imageService.DeleteImage(dto.ThumbnailAddress);

            var message = sqlEx.Message;
            var match = Regex.Match(message, @"with unique index '(.+?)'");

            var indexName = match.Success ? match.Groups[1].Value : "UnknownIndex";

            if (indexName.Contains("Title"))
                indexName = "Title";
            else if (indexName.Contains("Description"))
                indexName = "Description";
            else if (indexName.Contains("Slug"))
                indexName = "Slug";
            else
                indexName = "Unknown";

            throw new UniqueIndexValidationException(nameof(CityDTO), indexName);
        }
        catch
        {
            imageService.DeleteImage(dto.ThumbnailAddress);
            throw;
        }
    }

    public IQueryable<ProductDTO> GetAll()
    =>productRepository.GetAll().ProjectTo<ProductDTO>(mapper.ConfigurationProvider);
    //=> productRepository.GetAll()
    //    .AsNoTracking()
    //    .Include(p => p.ProductFeatures).ThenInclude(pf => pf.Feature)
    //    .Include(p => p.Tags)
    //    .Include(p => p.Category)
    //    .ProjectTo<ProductDTO>(mapper.ConfigurationProvider);

    public IQueryable<ProductDTO> GetById(int id)
        => productRepository.GetAll().Where(x => x.Id == id)
        .ProjectTo<ProductDTO>(mapper.ConfigurationProvider);

    public async Task<int> UpdateAsync(UpdateProductInput input, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(input.Title))
            throw new InvalidStringTypeException(nameof(input.Title));
        if (string.IsNullOrWhiteSpace(input.Description))
            throw new InvalidStringTypeException(nameof(input.Description));

        if (input.ImageAddresses.Count < 1)
            throw new Exception();

        if (!await productRepository.GetAll()
            .Where(x => x.Id == input.Id).AnyAsync(ct))
            throw new NotFoundException(nameof(Product), input.Id);

        var tagEntities = await tagRepository.GetAll()
            .AsTracking()
            .Where(t => input.TagIds.Contains(t.Id))
            .ToListAsync(ct);

        var missingTagIds = input.TagIds.Except(tagEntities.Select(t => t.Id)).ToList();
        if (missingTagIds.Any())
            throw new DependedObjectsNotFoundException(nameof(Tag), $"تگ ها پیدا نشدند: {string.Join(",", missingTagIds)}");

        var dto = mapper.Map<ProductDTO>(input);

        if (imageService.GetFilePath(input.ThumbnailAddress) is null)
            throw new DependedObjectsNotFoundException(nameof(Product), nameof(dto.ThumbnailAddress));

        foreach (var image in input.ImageAddresses)
        {
            if (imageService.GetFilePath(image) is null)
                throw new DependedObjectsNotFoundException(nameof(Product), nameof(dto.ImageAddresses));
        }

        var product = mapper.Map<Product>(dto);

        product.Tags = tagEntities;

        product.Slug = SlugHelper.GenerateSlug(product.Title);

        productRepository.Update(product);

        try
        {
            await productRepository.SaveChangesAsync(ct);
            return product.Id;
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx)
        {
            // FK violation
            if (sqlEx.Number == 547)
            {
                var dependedObject = SqlExceptionHelper.ParseForeignKeyError(sqlEx);
                throw new DependedObjectsNotFoundException(nameof(Product), dependedObject);
            }

            // Unique index violation
            if (sqlEx.Number == 2601 || sqlEx.Number == 2627)
            {
                var fieldName = SqlExceptionHelper.ParseUniqueIndexError(sqlEx);
                throw new UniqueIndexValidationException(nameof(Product), fieldName);
            }

            throw;
        }

    }

    public async Task<int> AddImageAsync(string ImageAdress, int id, CancellationToken ct)
    {
        var product = await productRepository.GetAll()
            .Where(x => x.Id == id)
            .FirstOrDefaultAsync(ct);

        if (product is null)
            throw new NotFoundException(nameof(Product), id);

        product.ImageAddresses.Add(ImageAdress);
        productRepository.Update(product);
        await productRepository.SaveChangesAsync(ct);
        return id;
    }


    public async Task<int> DeleteAsync(int id, CancellationToken ct)
    {
        var product = await productRepository.GetAll()
            .FirstOrDefaultAsync(x => x.Id == id, ct);


        if (product is null)
            throw new NotFoundException(nameof(City), id);

        foreach (var address in product.ImageAddresses)
        {
            imageService.DeleteImage(address);
        }

        imageService.DeleteImage(product.ThumbnailAddress);

        productRepository.Delete(product);

        try
        {
            await productRepository.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx
                                           && sqlEx.Number == 547)
        {
            var dependedObject = "Unknown";
            if (sqlEx.Message.Contains("Tag"))
                dependedObject = "Tag";
            else if (sqlEx.Message.Contains("Feature"))
                dependedObject = nameof(ProductFeature);

            throw new RestrictedDeleteException(nameof(Product), dependedObject);
        }

        return id;
    }
}
