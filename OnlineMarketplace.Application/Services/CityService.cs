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


public class CityService(
    IGenericRepository<City> cityRepository,
    IMapper mapper
    ) : ICityService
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
    public async Task AddAsync(CreateNewCityInput input, CancellationToken ct)
    {
        if (string.IsNullOrEmpty(input.Name))
            throw new InvalidStringTypeException(nameof(input.Name));

        input.Name = input.Name.TrimAll();

        var dto = mapper.Map<CityDTO>(input);
        var entity = mapper.Map<City>(dto);
        await cityRepository.AddAsync(entity, ct);
        try
        {
            await cityRepository.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx && sqlEx.Number == 547)
        {
            throw new DependedObjectsNotFoundException(nameof(CityDTO), nameof(ProvinceDTO));
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx &&
        (sqlEx.Number == 2601 || sqlEx.Number == 2627))
        {
            var message = sqlEx.Message;
            var match = Regex.Match(message, @"with unique index '(.+?)'");

            var indexName = match.Success ? match.Groups[1].Value : "UnknownIndex";

            if (indexName.Contains("PrefixNumber"))
                indexName = "PrefixNumber";
            else
                indexName = "Unknown";

            throw new UniqueIndexValidationException(nameof(CityDTO), indexName);
        }
    }

    /// <summary>
    /// Retrieves all cities from the system.
    /// </summary>
    /// <returns>An IQueryable containing CityDTO objects representing all cities.</returns>
    public IQueryable<CityDTO> GetAll()
        => cityRepository.GetAll<CityDTO>();

    /// <summary>
    /// Retrieves a city from the system by its ID.
    /// </summary>
    /// <param name="id">The ID of the city stored in the database.</param>
    /// <returns>An IQueryable containing the CityDTO object representing the city, or null if not found.</returns>
    public IQueryable<CityDTO> GetById(int id)
        => cityRepository.GetAll()
        .Where(x => x.Id == id)
        .ProjectTo<CityDTO>(mapper.ConfigurationProvider);

    /// <summary>
    /// Updates the properties of an existing city in the system.
    /// </summary>
    /// <param name="input">The input data for updating the city, received from the GraphQL layer.</param>
    /// <param name="ct">A cancellation token to cancel the operation.</param>
    /// <returns>A task representing the asynchronous operation, returning the ID of the updated city.</returns>
    /// <exception cref="NotFoundException">Thrown when the city with the specified ID is not found.</exception>
    public async Task<int> UpdateAsync(UpdateCityInput input, CancellationToken ct)
    {
        if (string.IsNullOrEmpty(input.Name))
            throw new InvalidStringTypeException(nameof(input.Name));

        input.Name = input.Name.TrimAll();

        var entity = await cityRepository.GetAll()
            .Where(x => x.Id == input.Id)
            .FirstOrDefaultAsync(ct);

        if (entity is null)
            throw new NotFoundException(nameof(CityDTO), input.Id);

        var dto = mapper.Map<CityDTO>(input);
        entity = mapper.Map<City>(dto);

        cityRepository.Update(entity);
        await cityRepository.SaveChangesAsync(ct);

        return input.Id;
    }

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
    public async Task<int> DeleteAsync(int id, CancellationToken ct)
    {
        var city = cityRepository.GetAll().Where(x => x.Id == id).FirstOrDefault();
        if (city is null)
            throw new NotFoundException(nameof(City), id);
        cityRepository.Delete(city);
        try
        {
            await cityRepository.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx
                                           && sqlEx.Number == 547)
        {
            throw new RestrictedDeleteException(nameof(CityDTO), nameof(VendorDTO));
        }
        return id;
    }

}
