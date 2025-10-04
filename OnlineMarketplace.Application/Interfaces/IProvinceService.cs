using OnlineMarketplace.Application.DTOs;
using OnlineMarketplace.Application.Inputs;
using OnlineMarketplace.Helpers.Errors;

namespace OnlineMarketplace.Application.Interfaces;

public interface IProvinceService
{
    /// <summary>
    /// Adds a new province to the system.
    /// </summary>
    /// <param name="input">The input data for creating a new province, received from the GraphQL layer.</param>
    /// <param name="ct">A cancellation token to cancel the operation.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    /// <exception cref="UniqueIndexValidationException">
    /// Thrown when a unique constraint violation occurs, such as attempting to add a province with a duplicate name.
    /// </exception>
    Task AddAsync(CreateNewProvinceInput input, CancellationToken ct);

    /// <summary>
    /// Retrieves all provinces from the system.
    /// </summary>
    /// <returns>An IQueryable containing ProvinceDTO objects representing all provinces.</returns>
    IQueryable<ProvinceDTO> GetAll();

    /// <summary>
    /// Retrieves a province from the system by its ID.
    /// </summary>
    /// <param name="id">The ID of the province stored in the database.</param>
    /// <returns>An IQueryable containing the ProvinceDTO object representing the province, or null if not found.</returns>
    IQueryable<ProvinceDTO> GetById(int id);

    /// <summary>
    /// Updates the properties of an existing province in the system.
    /// </summary>
    /// <param name="input">The input data for updating the province, received from the GraphQL layer.</param>
    /// <param name="ct">A cancellation token to cancel the operation.</param>
    /// <returns>A task representing the asynchronous operation, returning the ID of the updated province.</returns>
    /// <exception cref="NotFoundException">Thrown when the province with the specified ID is not found.</exception>
    /// <exception cref="UniqueIndexValidationException">
    /// Thrown when a unique constraint violation occurs, such as attempting to update a province with a duplicate name or prefix number.
    /// </exception>
    Task<int> UpdateAsync(UpdateProvinceInput input, CancellationToken ct);

    /// <summary>
    /// Deletes a province from the system by its ID.
    /// </summary>
    /// <param name="id">The ID of the province stored in the database.</param>
    /// <param name="ct">A cancellation token to cancel the operation.</param>
    /// <returns>A task representing the asynchronous operation, returning the ID of the deleted province.</returns>
    /// <exception cref="NotFoundException">Thrown when the province with the specified ID is not found.</exception>
    /// <exception cref="RestrictedDeleteException">
    /// Thrown when the province cannot be deleted due to existing dependencies, such as associated cities.
    /// </exception>
    Task<int> DeleteAsync(int id, CancellationToken ct);

}
