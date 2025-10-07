using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using OnlineMarketplace.Application.DTOs;
using OnlineMarketplace.Application.Inputs;
using OnlineMarketplace.Application.Interfaces;
using OnlineMarketplace.DataAccess.Interfaces;
using OnlineMarketplace.Domain.DBModels;
using OnlineMarketplace.Helpers.Errors;
using OnlineMarketplace.Helpers.Source;
using System.Text.RegularExpressions;

namespace OnlineMarketplace.Application.Services;

public class ProductService(
    IMapper mapper,
    IGenericRepository<Product> productRepository,
    IGenericRepository<Tag> tagRepository) : IProductService
{
    public async Task AddAsync(CreateNewProductInput input, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(input.Title))
            throw new InvalidStringTypeException(input.Title);
        if (string.IsNullOrWhiteSpace(input.Description))
            throw new InvalidStringTypeException(input.Title);

        var dto = mapper.Map<ProductDTO>(input);

        dto.Slug = SlugHelper.GenerateSlug(name: dto.Title);

        var entity = mapper.Map<Product>(dto);

        var tags = await tagRepository.GetAll()
            .AsTracking()
            .Where(x => input.TagIds.Contains(x.Id))
            .ToListAsync(ct);


        entity.Tags = tags;

        if (entity.Tags.Count < input.TagIds.Count)
            throw new DependedObjectsNotFound(nameof(Product), nameof(Tag));

        await productRepository.AddAsync(entity, ct);


        try
        {
            await productRepository.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx && sqlEx.Number == 547)
        {
            var dependedObject = "Unknown";
            if (sqlEx.Message.Contains("Unit"))
                dependedObject = "Unit";
            else if (sqlEx.Message.Contains("Color"))
                dependedObject = "Color";
            else if (sqlEx.Message.Contains("Category"))
                dependedObject = "ProductCategory";
            throw new DependedObjectsNotFound(nameof(Product), dependedObject);

        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx &&
        (sqlEx.Number == 2601 || sqlEx.Number == 2627))
        {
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
    }

    public IQueryable<ProductDTO> GetAll()
        => productRepository.GetAll<ProductDTO>();

    public IQueryable<ProductDTO> GetById(int id)
        => productRepository.GetAll().Where(x => x.Id == id)
        .ProjectTo<ProductDTO>(mapper.ConfigurationProvider);

    public async Task<int> UpdateAsync(UpdateProductInput input, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(input.Title))
            throw new InvalidStringTypeException(input.Title);
        if (string.IsNullOrWhiteSpace(input.Description))
            throw new InvalidStringTypeException(input.Title);

        if (!await productRepository.GetAll()
            .Where(x => x.Id == input.Id).AnyAsync(ct))
            throw new NotFoundException(nameof(Product), input.Id);

        var dto = mapper.Map<ProductDTO>(input);

        dto.Slug = SlugHelper.GenerateSlug(name: dto.Title);

        var tags = await tagRepository.GetAll()
            .AsTracking()
            .Where(x => input.TagIds.Contains(x.Id))
            .ToListAsync(ct);

        var entity = mapper.Map<Product>(dto);

        entity.Tags = tags;

        productRepository.Update(entity);

        try
        {
            await productRepository.SaveChangesAsync(ct);
            return entity.Id;
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx && sqlEx.Number == 547)
        {
            var dependedObject = "Unknown";
            if (sqlEx.Message.Contains("Unit"))
                dependedObject = "Unit";
            else if (sqlEx.Message.Contains("Color"))
                dependedObject = "Color";
            else if (sqlEx.Message.Contains("Category"))
                dependedObject = "ProductCategory";
            throw new DependedObjectsNotFound(nameof(Product), dependedObject);

        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx &&
        (sqlEx.Number == 2601 || sqlEx.Number == 2627))
        {
            var message = sqlEx.Message;

            Console.WriteLine(message);
            var match = Regex.Match(message, @"with unique index '(.+?)'");

            var indexName = match.Success ? match.Groups[1].Value : "UnknownIndex";

            Console.WriteLine(indexName);

            if (indexName.Contains("Title"))
                indexName = "Title";
            else if (indexName.Contains("Slug"))
                indexName = "Slug";
            else
                indexName = "Unknown";

            throw new UniqueIndexValidationException(nameof(Product), indexName);
        }
    }

    public async Task<int> DeleteAsync(int id, CancellationToken ct)
    {
        var province = await productRepository.GetAll()
            .FirstOrDefaultAsync(x => x.Id == id, ct);
        if (province is null)
            throw new NotFoundException(nameof(City), id);
        productRepository.Delete(province);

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

            throw new RestrictedDeleteException(nameof(productRepository), nameof(dependedObject));
        }

        return id;
    }
}
