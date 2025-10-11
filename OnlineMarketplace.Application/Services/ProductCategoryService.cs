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
using System.Threading;

namespace OnlineMarketplace.Application.Services;

public class ProductCategoryService(
    IGenericRepository<ProductCategory> productCategoryRepository,
    IMapper mapper) : IProductCategoryService
{

    private async Task EnsureNoCycleAsync(int categoryId, int? newParentId, CancellationToken cancellationToken)
    {
        if (newParentId == null) return;
        if (categoryId == newParentId) throw new InvalidOperationException("Cannot set itself as parent.");

        var current = await productCategoryRepository
            .GetAll().Where(x => x.Id == newParentId.Value)
            .FirstOrDefaultAsync(cancellationToken);
        while (current != null)
        {
            if (current.Id == categoryId)
                throw new RestrictedUpdateException(RestrictedUpdateReason.CycleJoin);
            if (current.ParentId == null) return;
            current = await productCategoryRepository.GetAll()
                .Where(x => x.Id == current.ParentId.Value)
                .FirstOrDefaultAsync(cancellationToken);
        }
    }

    /// <summary>
    /// Adds a new product category to the system.
    /// </summary>
    /// <param name="input">The input data for creating a new product category, received from the GraphQL layer.</param>
    /// <param name="ct">A cancellation token to cancel the operation.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    /// <exception cref="InvalidNameException">Thrown when the provided category name is null or consists only of whitespace.</exception>
    /// <exception cref="DependedObjectsNotFound">Thrown when the associated parent category is not found in the database.</exception>
    /// <exception cref="UniqueIndexValidationException">
    /// Thrown when a unique constraint violation occurs, such as attempting to add a category with a duplicate name or slug.
    /// </exception>
    public async Task AddAsync(CreateNewProductCategoryInput input, CancellationToken ct)
    {
        if (string.IsNullOrEmpty(input.Name))
            throw new InvalidStringTypeException(nameof(input.Name));

        var dto = mapper.Map<ProductCategoryDTO>(input);

        dto.Name = input.Name.Trim();
        dto.Slug = SlugHelper.GenerateSlug(name: input.Name);

        if (input.ParentId.HasValue)
        {
            var level = await productCategoryRepository.GetAll()
                .Where(x => x.Id == dto.ParentId)
                .Select(x => x.Level)
                .FirstOrDefaultAsync(ct);

            Console.WriteLine($"level is {level}");
            dto.Level = ++level;
        }
        else
        {
            dto.Level = 0;
        }

        var entity = mapper.Map<ProductCategory>(dto);

        await productCategoryRepository.AddAsync(entity, ct);
        try
        {
            await productCategoryRepository.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx && sqlEx.Number == 547)
        {
            throw new DependedObjectsNotFoundException(nameof(ProductCategory), nameof(ProductCategory));
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx &&
        (sqlEx.Number == 2601 || sqlEx.Number == 2627))
        {
            var message = sqlEx.Message;
            var match = Regex.Match(message, @"with unique index '(.+?)'");

            var indexName = match.Success ? match.Groups[1].Value : "UnknownIndex";

            if (indexName.Contains("Slug"))
                indexName = "Slug";
            else if (indexName.Contains("Name"))
                indexName = "Name";
            else
                indexName = "Unknown";

            throw new UniqueIndexValidationException(nameof(ProductCategory), indexName);
        }
    }

    /// <summary>
    /// Retrieves all product categories from the system.
    /// </summary>
    /// <returns>An IQueryable containing ProductCategoryDTO objects representing all product categories.</returns>
    public IQueryable<ProductCategoryDTO> GetAll()
    {
        return productCategoryRepository.GetAll()
                .AsNoTracking()
                .ProjectTo<ProductCategoryDTO>(mapper.ConfigurationProvider);
    }

    /// <summary>
    /// Retrieves all product categories from the system.
    /// </summary>
    /// <returns>An IQueryable containing ProductCategoryDTO objects representing all product categories.</returns>
    public async Task<List<ProductCategoryTreeDTO>> GetAllTreeAsync(CancellationToken ct)
    {
        var entities = await productCategoryRepository.GetAll()
            .AsNoTracking()
            .OrderBy(c => c.Level)
            .ThenBy(c => c.Name)
            .ToListAsync(ct);

        var flatDtos = mapper.Map<List<ProductCategoryTreeDTO>>(entities);

        var dict = flatDtos.ToDictionary(d => d.Id);

        //foreach (var node in flatDtos)
        //{
        //    if (node.ParentId.HasValue && dict.TryGetValue(node.ParentId.Value, out var parent))
        //    {
        //        parent.Children.Add(node);
        //    }
        //}

        var roots = dict.Values
            .Where(x => x.ParentId == null)
            .OrderBy(x => x.Name)
            .ToList();

        return roots;
    }

    /// <summary>
    /// Retrieves all product categories from the system as a flat list.
    /// </summary>
    /// <returns>
    /// A task representing the asynchronous operation, returning a list of <see cref="ProductCategoryDTO"/> objects.
    /// Each object represents a single product category without hierarchical children.
    /// </returns>
    public async Task<List<ProductCategoryDTO>> GetAllAsync()
    {
        return await productCategoryRepository
            .GetAll()
            .AsNoTracking()
            .ProjectTo<ProductCategoryDTO>(mapper.ConfigurationProvider)
            .ToListAsync();
    }

    /// <summary>
    /// Retrieves a product category from the system by its ID.
    /// </summary>
    /// <param name="id">The ID of the product category stored in the database.</param>
    /// <returns>An IQueryable containing the ProductCategoryDTO object representing the product category, or null if not found.</returns>
    public IQueryable<ProductCategoryDTO> GetById(int id)
        => productCategoryRepository.GetAll()
        .Where(x => x.Id == id)
        .Include(x => x.Parent)
        .ProjectTo<ProductCategoryDTO>(mapper.ConfigurationProvider);

    /// <summary>
    /// Updates the properties of an existing product category in the system.
    /// </summary>
    /// <param name="input">The input data for updating the product category, received from the GraphQL layer.</param>
    /// <param name="ct">A cancellation token to cancel the operation.</param>
    /// <returns>A task representing the asynchronous operation, returning the ID of the updated product category.</returns>
    /// <exception cref="NotFoundException">Thrown when the product category with the specified ID is not found.</exception>
    /// <exception cref="InvalidNameException">Thrown when the provided category name is null or consists only of whitespace.</exception>
    /// <exception cref="UniqueIndexValidationException">
    /// Thrown when a unique constraint violation occurs, such as attempting to update a category with a duplicate name or slug.
    /// </exception>
    /// <exception cref="RestrictedUpdateException">Thrown when there is possiblity of cycle join in database.</exception>
    public async Task<int> UpdateAsync(UpdateProductCategoryInput input, CancellationToken ct)
    {
        if (string.IsNullOrEmpty(input.Name))
            throw new InvalidStringTypeException(nameof(input.Name));

        if (!await productCategoryRepository.GetAll()
            .Where(x => x.Id == input.Id)
            .AnyAsync(ct))
            throw new NotFoundException(nameof(ProductCategory), input.Id);

        if (string.IsNullOrWhiteSpace(input.Name))
            throw new InvalidNameException();
        input.Name = input.Name.Trim();

        var dto = mapper.Map<ProductCategoryDTO>(input);
        dto.Slug = SlugHelper.GenerateSlug(dto.Name);

        if (input.ParentId.HasValue)
        {
            await EnsureNoCycleAsync(input.Id, input.ParentId, ct);
            var level = await productCategoryRepository.GetAll()
                .Where(x => x.Id == dto.ParentId)
                .Select(x => x.Level)
                .FirstOrDefaultAsync(ct);

            dto.Level = ++level;
        }
        else
        {
            dto.Level = 0;
        }
        Console.WriteLine(dto.Level);
        var entity = mapper.Map<ProductCategory>(dto);
        productCategoryRepository.Update(entity);

        try
        {
            await productCategoryRepository.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx &&
        (sqlEx.Number == 2601 || sqlEx.Number == 2627))
        {
            var message = sqlEx.Message;
            var match = Regex.Match(message, @"with unique index '(.+?)'");

            var indexName = match.Success ? match.Groups[1].Value : "UnknownIndex";

            if (indexName.Contains("Name"))
                indexName = "Name";
            else if (indexName.Contains("Slug"))
                indexName = "Slug";
            else
                indexName = "Unknown";

            throw new UniqueIndexValidationException(nameof(ProductCategory), indexName);
        }
        return input.Id;
    }

    /// <summary>
    /// Deletes a product category from the system by its ID.
    /// </summary>
    /// <param name="id">The ID of the product category stored in the database.</param>
    /// <param name="ct">A cancellation token to cancel the operation.</param>
    /// <returns>A task representing the asynchronous operation, returning the ID of the deleted product category.</returns>
    /// <exception cref="NotFoundException">Thrown when the product category with the specified ID is not found.</exception>
    /// <exception cref="RestrictedDeleteException">
    /// Thrown when the product category cannot be deleted due to existing dependencies, such as associated subcategories or products.
    /// </exception>
    public async Task<int> DeleteAsync(int id, CancellationToken ct)
    {
        var productCategory = await productCategoryRepository.GetAll()
            .Where(x => x.Id == id).FirstOrDefaultAsync(ct);
        if (productCategory is null)
            throw new NotFoundException(nameof(ProductCategory), id);
        Console.WriteLine($"deleting category {productCategory.Id} {productCategory.Children.ToList().Count}");
        productCategoryRepository.Delete(productCategory);
        try
        {
            await productCategoryRepository.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx
                                           && sqlEx.Number == 547)
        {
            var dependedName = "Unknown";
            if (sqlEx.Message.Contains("ProductCategory"))
                dependedName = "ProductCategory";
            else if (sqlEx.Message.Contains("Product"))
                dependedName = "Product";


            throw new RestrictedDeleteException(nameof(ProductCategory), dependedName);
        }
        return id;
    }
}
