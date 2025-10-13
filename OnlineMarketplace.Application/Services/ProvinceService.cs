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

public class ProvinceService(
    IGenericRepository<Province> provinceRepository,
    IMapper mapper) : IProvinceService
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
    public async Task AddAsync(CreateNewProvinceInput input, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(input.Name))
            throw new InvalidStringTypeException(input.Name);
        if (string.IsNullOrWhiteSpace(input.PrefixNumber))
            throw new InvalidStringTypeException(input.PrefixNumber);

        input.Name = input.Name.TrimAll();
        input.PrefixNumber = input.PrefixNumber.TrimAll();

        var dto = mapper.Map<ProvinceDTO>(input);
        var entity = mapper.Map<Province>(dto);
        await provinceRepository.AddAsync(entity, ct);
        try
        {
            await provinceRepository.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx &&
        (sqlEx.Number == 2601 || sqlEx.Number == 2627))
        {
            var message = sqlEx.Message;
            var match = Regex.Match(message, @"with unique index '(.+?)'");

            var indexName = match.Success ? match.Groups[1].Value : "UnknownIndex";

            Console.WriteLine(indexName);


            if (indexName.Contains("Name"))
                indexName = "Name";
            else
                indexName = "Unknown";

            throw new UniqueIndexValidationException(nameof(ProvinceDTO), indexName);
        }
    }

    /// <summary>
    /// Retrieves all provinces from the system.
    /// </summary>
    /// <returns>An IQueryable containing ProvinceDTO objects representing all provinces.</returns>
    public IQueryable<ProvinceDTO> GetAll()
        => provinceRepository.GetAll<ProvinceDTO>();

    /// <summary>
    /// Retrieves a province from the system by its ID.
    /// </summary>
    /// <param name="id">The ID of the province stored in the database.</param>
    /// <returns>An IQueryable containing the ProvinceDTO object representing the province, or null if not found.</returns>
    public IQueryable<ProvinceDTO> GetById(int id)
        => provinceRepository.GetAll()
        .Where(x => x.Id == id)
        .ProjectTo<ProvinceDTO>(mapper.ConfigurationProvider);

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
    public async Task<int> UpdateAsync(UpdateProvinceInput input, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(input.Name))
            throw new InvalidStringTypeException(input.Name);
        if (string.IsNullOrWhiteSpace(input.PrefixNumber))
            throw new InvalidStringTypeException(input.PrefixNumber);

        input.Name = input.Name.TrimAll();
        input.PrefixNumber = input.PrefixNumber.TrimAll();

        var entity = await provinceRepository.GetAll()
                    .Where(x => x.Id == input.Id)
                    .FirstOrDefaultAsync(ct);

        if (entity is null)
            throw new NotFoundException(nameof(City), input.Id);

        var dto = mapper.Map<ProvinceDTO>(input);
        entity = mapper.Map<Province>(dto);
        provinceRepository.Update(entity);

        try
        {
            await provinceRepository.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx &&
        (sqlEx.Number == 2601 || sqlEx.Number == 2627))
        {
            var message = sqlEx.Message;
            var match = Regex.Match(message, @"with unique index '(.+?)'");

            var indexName = match.Success ? match.Groups[1].Value : "UnknownIndex";

            if (indexName.Contains("Name"))
                indexName = "Name";
            else if (indexName.Contains("PrefixNumber"))
                indexName = "PrefixNumber";
            else
                indexName = "Unknown";

            throw new UniqueIndexValidationException(nameof(ProvinceDTO), indexName);
        }

        return input.Id;
    }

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
    public async Task<int> DeleteAsync(int id, CancellationToken ct)
    {
        var province = await provinceRepository.GetAll()
            .FirstOrDefaultAsync(x => x.Id == id, ct);
        if (province is null)
            throw new NotFoundException(nameof(City), id);
        provinceRepository.Delete(province);

        try
        {
            await provinceRepository.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx
                                           && sqlEx.Number == 547)
        {
            throw new RestrictedDeleteException(nameof(ProvinceDTO), nameof(CityDTO));
        }

        return id;
    }
}
