using OnlineMarketplace.Application.DTOs;
using OnlineMarketplace.Application.Inputs;
using OnlineMarketplace.Helpers.Errors;

namespace OnlineMarketplace.Application.Interfaces;

public interface IProductCategoryService
{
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
    Task AddAsync(CreateNewProductCategoryInput input, CancellationToken ct);

    /// <summary>
    /// Retrieves all product categories from the system.
    /// </summary>
    /// <returns>An IQueryable containing ProductCategoryDTO objects representing all product categories.</returns>
    IQueryable<ProductCategoryDTO> GetAll();

    /// <summary>
    /// Retrieves all product categories from the system as a flat list.
    /// </summary>
    /// <returns>
    /// A task representing the asynchronous operation, returning a list of <see cref="ProductCategoryDTO"/> objects.
    /// Each object represents a single product category without hierarchical children.
    /// </returns>
    Task<List<ProductCategoryDTO>> GetAllAsync();

    /// <summary>
    /// Retrieves a product category from the system by its ID.
    /// </summary>
    /// <param name="id">The ID of the product category stored in the database.</param>
    /// <returns>An IQueryable containing the ProductCategoryDTO object representing the product category, or null if not found.</returns>
    IQueryable<ProductCategoryDTO> GetById(int id);

    /// <summary>
    /// Retrieves all product categories from the system and organizes them into a hierarchical tree structure.
    /// </summary>
    /// <returns>
    /// A task representing the asynchronous operation, returning a list of root <see cref="ProductCategoryTreeDTO"/> objects.
    /// Each object contains its children categories recursively.
    /// </returns>
    Task<List<ProductCategoryTreeDTO>> GetTreeAsync(CancellationToken cancellationToken);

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
    Task<int> UpdateAsync(UpdateProductCategoryInput input, CancellationToken ct);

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
    Task<int> DeleteAsync(int id, CancellationToken ct);
}
