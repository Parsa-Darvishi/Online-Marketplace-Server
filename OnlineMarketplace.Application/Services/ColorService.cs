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

public class ColorService(
    IGenericRepository<Color> colorRepository,
    IMapper mapper
    ) : IColorService
{
    /// <summary>
    /// Adds a new color to the database.
    /// Maps the input model to a DTO and then to a Color entity before saving.
    /// Handles unique constraint violations and throws a <see cref="UniqueIndexValidationException"/> if a duplicate is detected.
    /// </summary>
    /// <param name="input">The input model containing the details of the color to be added.</param>
    /// <param name="ct">A cancellation token to cancel the operation if needed.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    /// <exception cref="UniqueIndexValidationException">
    /// Thrown when attempting to add a color that would violate a unique index constraint in the database.
    /// </exception>
    public async Task AddAsync(CreateNewColorInput input, CancellationToken ct)
    {
        if (string.IsNullOrEmpty(input.ColorName))
            throw new InvalidStringTypeException(nameof(input.ColorName));

        if (string.IsNullOrEmpty(input.ColorCode))
            throw new InvalidStringTypeException(nameof(input.ColorCode));

        input.ColorCode = input.ColorCode.TrimAll();
        input.ColorName = input.ColorName.TrimAll();

        var dto = mapper.Map<ColorDTO>(input);
        var entity = mapper.Map<Color>(dto);
        await colorRepository.AddAsync(entity, ct);
        try
        {
            await colorRepository.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx &&
                                        (sqlEx.Number == 2601 || sqlEx.Number == 2627))
        {
            var userMessage = SqlExceptionHelper.ParseUniqueIndexError(sqlEx);
            throw new UniqueIndexValidationException(entityName: nameof(Color), propertyName: userMessage);
        }
    }

    /// <summary>
    /// Deletes an existing color from the database by its identifier.
    /// First, it retrieves the color entity; if not found, throws a <see cref="NotFoundException"/>.
    /// Handles foreign key constraint violations and throws a <see cref="DeleteConflictException"/> if the color is referenced elsewhere.
    /// </summary>
    /// <param name="id">The unique identifier of the color to be deleted.</param>
    /// <param name="ct">A cancellation token to cancel the operation if needed.</param>
    /// <returns>
    /// A <see cref="Task{int}"/> representing the asynchronous operation, 
    /// containing the identifier of the deleted color.
    /// </returns>
    /// <exception cref="NotFoundException">
    /// Thrown when no color with the specified <paramref name="id"/> exists in the database.
    /// </exception>
    /// <exception cref="DeleteConflictException">
    /// Thrown when the color cannot be deleted due to foreign key constraints (e.g., it is referenced by other entities).
    /// </exception>     
    public async Task<int> DeleteAsync(int id, CancellationToken ct)
    {
        var color = await colorRepository.GetAll()
            .FirstOrDefaultAsync(c => c.Id == id, ct); 
        if (color is null)
            throw new NotFoundException(entityName: nameof(Color), entityId: id);
        colorRepository.Delete(color);
        try
        {
            await colorRepository.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx && sqlEx.Number == 547)
        {
            throw new DeleteConflictException(entityName: nameof(Color), entityId: id);
        }
        return id;
    }

    /// <summary>
    /// Retrieves all colors from the database.
    /// Maps the Color entities to <see cref="ColorDTO"/> objects using AutoMapper.
    /// Returns an <see cref="IQueryable{ColorDTO}"/> enabling flexible querying and deferred execution.
    /// </summary>
    /// <returns>
    /// An <see cref="IQueryable{ColorDTO}"/> containing all colors in the database.
    /// </returns>
    public IQueryable<ColorDTO> GetAll()
    {
        return colorRepository.GetAll()
             .ProjectTo<ColorDTO>(mapper.ConfigurationProvider);
    }

    /// <summary>
    /// Retrieves a color from the database by its unique identifier <paramref name="id"/>.
    /// Filters the color entities by <paramref name="id"/> and maps the result to <see cref="ColorDTO"/> using AutoMapper.
    /// Returns an <see cref="IQueryable{ColorDTO}"/> that supports additional filtering, sorting, and deferred execution.
    /// </summary>
    /// <param name="id">The unique identifier of the color to retrieve.</param>
    /// <returns>
    /// An <see cref="IQueryable{ColorDTO}"/> containing the color with the specified identifier.
    /// If no color is found, the result will be an empty queryable.
    /// </returns>
    public IQueryable<ColorDTO> GetById(int id)
    {
        return colorRepository.GetAll()
            .Where(c => c.Id == id)
            .ProjectTo<ColorDTO>(mapper.ConfigurationProvider); 
    }

    /// <summary>
    /// Updates an existing color by its ID using the provided input.
    /// Throws <see cref="NotFoundException"/> if the color does not exist,
    /// and <see cref="UniqueIndexValidationException"/> if a unique constraint is violated.
    /// </summary>
    /// <param name="input">Updated color data.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The ID of the updated color.</returns>
    /// <exception cref="NotFoundException">
    /// Thrown when no color with the specified ID exists.
    /// </exception>
    /// <exception cref="UniqueIndexValidationException">
    /// Thrown when the update would violate a unique constraint in the database.
    /// </exception>
    public async Task<int> UpdateAsync(UpdateColorInput input, CancellationToken ct)
    {
        if (string.IsNullOrEmpty(input.ColorName))
            throw new InvalidStringTypeException(nameof(input.ColorName));

        if (string.IsNullOrEmpty(input.ColorCode))
            throw new InvalidStringTypeException(nameof(input.ColorCode));

        input.ColorCode = input.ColorCode.TrimAll();
        input.ColorName = input.ColorName.TrimAll();

        var entity = await colorRepository.GetAll()
            .Where(x => x.Id == input.Id)
            .FirstOrDefaultAsync(ct);

        if (entity is null)
            throw new NotFoundException(nameof(Color), input.Id);

        var dto = mapper.Map<ColorDTO>(input);
        entity = mapper.Map<Color>(dto);

        colorRepository.Update(entity);

        try
        {
            await colorRepository.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx &&
                                          (sqlEx.Number == 2601 || sqlEx.Number == 2627))
        {
            var userMessage = SqlExceptionHelper.ParseUniqueIndexError(sqlEx);

            throw new UniqueIndexValidationException(entityName: nameof(Color), propertyName: userMessage);
        }

        return input.Id;
    }
}
