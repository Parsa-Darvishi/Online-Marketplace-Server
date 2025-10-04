using OnlineMarketplace.Application.DTOs;
using OnlineMarketplace.Application.Inputs;
using OnlineMarketplace.Helpers.Errors;

namespace OnlineMarketplace.Application.Interfaces;

public interface ICityService
{
    ///< summary >
    ///Adds a new city to the system.
    ///</summary>
    ///<param name = "input" > The input data for creating a new city, received from the GraphQL layer.</param>
    ///<param name = "ct" > A cancellation token to cancel the operation.</param>
    ///<returns>A task representing the asynchronous operation.</returns>
    ///<exception cref = "DependedObjectsNotFound" >
    ///Thrown when the associated province is not found in the database.
    ///</exception>
    ///<exception cref = "UniqueIndexValidationException" >
    ///Thrown when a unique constraint violation occurs, such as attempting to add a city with a duplicate name or other unique field.
    ///</exception>
    Task AddAsync(CreateNewCityInput input, CancellationToken ct);


    /// <summary>
    /// Retrieves all cities from the system.
    /// </summary>
    /// <returns>An IQueryable containing CityDTO objects representing all cities.</returns>
    IQueryable<CityDTO> GetAll();

    /// <summary>
    /// Retrieves a city from the system by its ID.
    /// </summary>
    /// <param name="id">The ID of the city stored in the database.</param>
    /// <returns>An IQueryable containing the CityDTO object representing the city, or null if not found.</returns>
    [UseProjection]
    IQueryable<CityDTO> GetById(int id);

    /// <summary>
    /// Updates the properties of an existing city in the system.
    /// </summary>
    /// <param name="input">The input data for updating the city, received from the GraphQL layer.</param>
    /// <param name="ct">A cancellation token to cancel the operation.</param>
    /// <returns>A task representing the asynchronous operation, returning the ID of the updated city.</returns>
    /// <exception cref="NotFoundException">Thrown when the city with the specified ID is not found.</exception>
    Task<int> UpdateAsync(UpdateCityInput input, CancellationToken ct);

    /// <summary>
    /// Deletes a city from the system by its ID.
    /// </summary>
    /// <param name="id">The ID of the city stored in the database.</param>
    /// <param name="ct">A cancellation token to cancel the operation.</param>
    /// <returns>A task representing the asynchronous operation, returning the ID of the deleted city.</returns>
    /// <exception cref="NotFoundException">Thrown when the city with the specified ID is not found.</exception>
    /// <exception cref="RestrictedDeleteException">
    /// Thrown when the city cannot be deleted due to existing dependencies, such as associated vendors.
    /// </exception>
    Task<int> DeleteAsync(int id, CancellationToken ct);
}
