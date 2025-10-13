using AutoMapper;
using AutoMapper.QueryableExtensions;
using HotChocolate.Types;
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

public class UnitService(
    IGenericRepository<Unit> unitRepository,
    IMapper mapper
    ) : IUnitService
{
    /// <summary>
    /// Adds a new unit to the database.
    /// Maps the input model to a <see cref="UnitDTO"/> and then to a <see cref="Unit"/> entity before saving.
    /// Handles unique constraint violations and throws a <see cref="UniqueIndexValidationException"/> if a duplicate is detected.
    /// </summary>
    /// <param name="input">The input model containing the details of the unit to be added.</param>
    /// <param name="ct">A cancellation token to cancel the operation if needed.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    /// <exception cref="UniqueIndexValidationException">
    /// Thrown when attempting to add a unit that would violate a unique index constraint in the database.
    /// </exception>
    public async Task AddAsync(CreateNewUnitInput input, CancellationToken ct)
    {
        if (string.IsNullOrEmpty(input.UnitName))
            throw new InvalidStringTypeException(nameof(input.UnitName));

        input.UnitName = input.UnitName.TrimAll();

        var dto = mapper.Map<UnitDTO>(input);
        var entity = mapper.Map<Unit>(dto);
       
        await unitRepository.AddAsync(entity, ct);
        try
        {
            await unitRepository.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx &&
                                        (sqlEx.Number == 2601 || sqlEx.Number == 2627))
        {
            var userMessage = SqlExceptionHelper.ParseUniqueIndexError(sqlEx);
            throw new UniqueIndexValidationException(entityName: nameof(Unit), propertyName: userMessage);
        }
    }

    /// <summary>
    /// Deletes an existing unit from the database by its identifier.
    /// First, it retrieves the unit entity; if not found, a <see cref="NotFoundException"/> is thrown.
    /// Handles foreign key constraint violations and throws a <see cref="DeleteConflictException"/>
    /// if the unit is referenced elsewhere.
    /// </summary>
    /// <param name="id">The unique identifier of the unit to be deleted.</param>
    /// <param name="ct">A cancellation token to cancel the operation if needed.</param>
    /// <returns>
    /// A <see cref="Task{int}"/> representing the asynchronous operation,
    /// containing the identifier of the deleted unit.
    /// </returns>
    /// <exception cref="NotFoundException">
    /// Thrown when no unit with the specified <paramref name="id"/> exists in the database.
    /// </exception>
    /// <exception cref="DeleteConflictException">
    /// Thrown when the unit cannot be deleted due to foreign key constraints (e.g., it is referenced by other entities).
    /// </exception>
    public async Task<int> DeleteAsync(int id, CancellationToken ct)
    {
        var entity = await unitRepository.GetAll()
            .FirstOrDefaultAsync(c => c.Id == id, ct);
        if (entity is null)
            throw new NotFoundException(entityName: nameof(Unit), entityId: id);
        unitRepository.Delete(entity);
        try
        {
            await unitRepository.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx && sqlEx.Number == 547)
        {
            throw new DeleteConflictException(entityName: nameof(Unit), entityId: id);
        }

        return id;
    }

    /// <summary>
    /// Retrieves all units from the database.
    /// Maps the <see cref="Unit"/> entities to <see cref="UnitDTO"/> objects using AutoMapper.
    /// Returns an <see cref="IQueryable{UnitDTO}"/> enabling flexible querying and deferred execution.
    /// </summary>
    /// <returns>
    /// An <see cref="IQueryable{UnitDTO}"/> containing all units in the database.
    /// </returns>
    public IQueryable<UnitDTO> GetAll()
    {
        return unitRepository.GetAll()
            .ProjectTo<UnitDTO>(mapper.ConfigurationProvider);
    }


    /// <summary>
    /// Retrieves a unit from the database by its unique identifier <paramref name="id"/>.
    /// Filters the unit entities by <paramref name="id"/> and maps the result to <see cref="UnitDTO"/> using AutoMapper.
    /// Returns an <see cref="IQueryable{UnitDTO}"/> that supports additional filtering, sorting, and deferred execution.
    /// </summary>
    /// <param name="id">The unique identifier of the unit to retrieve.</param>
    /// <returns>
    /// An <see cref="IQueryable{UnitDTO}"/> containing the unit with the specified identifier.
    /// If no unit is found, the result will be an empty queryable.
    /// </returns>
    public IQueryable<UnitDTO> GetById(int id)
    {
        return unitRepository.GetAll()
            .Where(c => c.Id == id)
            .ProjectTo<UnitDTO>(mapper.ConfigurationProvider);
    }


    /// <summary>
    /// Updates an existing unit in the database using the provided <paramref name="input"/> data.
    /// Retrieves the unit entity by <paramref name="input.Id"/>; if not found, a <see cref="OnlineMarketplace.Helpers.Errors.NotFoundException"/> is thrown.
    /// The input is mapped to <see cref="UnitDTO"/> and then to a <see cref="Unit"/> entity, which is updated in the repository.
    /// Handles unique constraint violations and throws a <see cref="OnlineMarketplace.Helpers.Errors.UniqueIndexValidationException"/> if a duplicate is detected.
    /// </summary>
    /// <param name="input">The input model containing the updated information for the unit.</param>
    /// <param name="ct">A cancellation token to cancel the operation if needed.</param>
    /// <returns>
    /// A <see cref="System.Threading.Tasks.Task{int}"/> representing the asynchronous operation,
    /// containing the identifier of the updated unit.
    /// </returns>
    /// <exception cref="OnlineMarketplace.Helpers.Errors.NotFoundException">
    /// Thrown when no unit with the specified <paramref name="input.Id"/> exists in the database.
    /// </exception>
    /// <exception cref="OnlineMarketplace.Helpers.Errors.UniqueIndexValidationException">
    /// Thrown when the update would violate a unique constraint in the database.
    /// </exception>
    public async Task<int> UpdateAsync(UpdateUnitInput input, CancellationToken ct)
    {
        if (string.IsNullOrEmpty(input.UnitName))
            throw new InvalidStringTypeException(nameof(input.UnitName));

        input.UnitName = input.UnitName.TrimAll();

        var entity = await unitRepository.GetAll()
            .FirstOrDefaultAsync(x => x.Id == input.Id, ct)
            ?? throw new NotFoundException(nameof(Unit), input.Id);

        var dto = mapper.Map<UnitDTO>(input);
        mapper.Map(dto, entity);

        unitRepository.Update(entity);

        try
        {
            await unitRepository.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx &&
                                          (sqlEx.Number == 2601 || sqlEx.Number == 2627))
        {
            var userMessage = SqlExceptionHelper.ParseUniqueIndexError(sqlEx);

            throw new UniqueIndexValidationException(entityName: nameof(Unit), propertyName: userMessage);
        }

        return input.Id;
    }
}
