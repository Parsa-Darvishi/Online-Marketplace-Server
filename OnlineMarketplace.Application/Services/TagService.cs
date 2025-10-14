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
using OnlineMarketplace.Domain.Enums;
using OnlineMarketplace.Helpers.Errors;
using OnlineMarketplace.Helpers.Source;
using Tag = OnlineMarketplace.Domain.DBModels.Tag;

namespace OnlineMarketplace.Application.Services;

public class TagService : ITagService
{
    private readonly IGenericRepository<Tag> _tagRepository;
    private readonly IMapper _mapper;

    public TagService(IGenericRepository<Tag> tagRepository, IMapper mapper)
    {
        _tagRepository = tagRepository ?? throw new ArgumentNullException(nameof(tagRepository));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    /// <summary>
    /// Adds a new tag to the database.
    /// Maps the input model to a <see cref="TagDTO"/> and then to a <see cref="Tag"/> entity before saving.
    /// Handles unique constraint violations and throws a <see cref="OnlineMarketplace.Helpers.Errors.UniqueIndexValidationException"/> if a duplicate is detected.
    /// </summary>
    /// <param name="input">The input model containing the details of the tag to be added.</param>
    /// <param name="ct">A cancellation token to cancel the operation if needed.</param>
    /// <returns>A <see cref="System.Threading.Tasks.Task"/> representing the asynchronous operation.</returns>
    /// <exception cref="OnlineMarketplace.Helpers.Errors.UniqueIndexValidationException">
    /// Thrown when attempting to add a tag that would violate a unique index constraint in the database.
    /// </exception>
    public async Task AddAsync(CreateNewTagInput input, CancellationToken ct)
    {
        if (string.IsNullOrEmpty(input.Name))
            throw new InvalidStringTypeException(nameof(input.Name));

        input.Name = input.Name.TrimAll();


        var dto = _mapper.Map<TagDTO>(input);
        var tag = _mapper.Map<Tag>(dto);
        await _tagRepository.AddAsync(tag);
        try
        {
            await _tagRepository.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx &&
                                        (sqlEx.Number == 2601 || sqlEx.Number == 2627))
        {
            var userFriendlyMessage = SqlExceptionHelper.ParseUniqueIndexError(sqlEx);
            throw new UniqueIndexValidationException(entityName: nameof(TagDTO), propertyName: userFriendlyMessage);
        }
    }

    /// <summary>
    /// Deletes an existing tag from the database by its identifier.
    /// First, it retrieves the tag entity; if not found, a <see cref="NotFoundException"/> is thrown.
    /// Handles foreign key constraint violations and throws a <see cref="DeleteConflictException"/> 
    /// if the tag is referenced elsewhere.
    /// </summary>
    /// <param name="id">The unique identifier of the tag to be deleted.</param>
    /// <param name="ct">A cancellation token to cancel the operation if needed.</param>
    /// <returns>
    /// A <see cref="System.Threading.Tasks.Task{int}"/> representing the asynchronous operation, 
    /// containing the identifier of the deleted tag.
    /// </returns>
    /// <exception cref="OnlineMarketplace.Helpers.Errors.NotFoundException">
    /// Thrown when no tag with the specified <paramref name="id"/> exists in the database.
    /// </exception>
    /// <exception cref="DeleteConflictException">
    /// Thrown when the tag cannot be deleted due to foreign key constraints (e.g., it is referenced by other entities).
    /// </exception>
    public async Task<int> DeleteAsync(int id, CancellationToken ct)
    {
        var tag = await _tagRepository.GetAll()
            .FirstOrDefaultAsync(t => t.Id == id, ct);
        if (tag is null)
            throw new NotFoundException(entityName: nameof(Tag), entityId: id);
        _tagRepository.Delete(tag);

        try
        {
            await _tagRepository.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx && sqlEx.Number == 547)
        {
            throw new DeleteConflictException(entityName: nameof(Tag), entityId: id);
        }
        return id;
    }

    /// <summary>
    /// Retrieves all tags from the database.
    /// Maps the Tag entities to <see cref="TagDTO"/> objects using AutoMapper.
    /// Returns an <see cref="IQueryable{TagDTO}"/> enabling flexible querying and deferred execution.
    /// </summary>
    /// <returns>
    /// An <see cref="IQueryable{TagDTO}"/> containing all tags in the database.
    /// </returns>
    public IQueryable<TagDTO> GetAll()
    {
        return _tagRepository.GetAll()
            .ProjectTo<TagDTO>(_mapper.ConfigurationProvider);
    }

    /// <summary>
    /// Retrieves a tag from the database by its unique identifier <paramref name="id"/>.
    /// Filters the tag entities by <paramref name="id"/> and maps the result to <see cref="TagDTO"/> using AutoMapper.
    /// Returns an <see cref="IQueryable{TagDTO}"/> that supports additional filtering, sorting, and deferred execution.
    /// </summary>
    /// <param name="id">The unique identifier of the tag to retrieve.</param>
    /// <returns>
    /// An <see cref="IQueryable{TagDTO}"/> containing the tag with the specified identifier.
    /// If no tag is found, the result will be an empty queryable.
    /// </returns>
    public IQueryable<TagDTO> GetById(int id)
    {
        return _tagRepository.GetAll()
            .Where(c => c.Id == id)
            .ProjectTo<TagDTO>(_mapper.ConfigurationProvider);
    }

    /// <summary>
    /// Retrieves multiple tags from the database by their unique identifiers <paramref name="ids"/>.
    /// Filters the tag entities by the provided identifiers and maps the results to <see cref="TagDTO"/> objects using AutoMapper.
    /// Returns an <see cref="IEnumerable{TagDTO}"/> containing all matching tags.
    /// </summary>
    /// <param name="ids">The collection of unique identifiers of the tags to retrieve.</param>
    /// <param name="ct">A cancellation token to cancel the operation if needed.</param>
    /// <returns>
    /// A <see cref="Task{IEnumerable{TagDTO}}"/> representing the asynchronous operation,
    /// containing the collection of matching tags. 
    /// If no tags are found, the result will be an empty collection.
    /// </returns>
    public async Task<IEnumerable<TagDTO>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken ct)
    {
        var idList = ids.Distinct().ToList();

        return await _tagRepository.GetAll()
            .Where(t => idList.Contains(t.Id))
            .ProjectTo<TagDTO>(_mapper.ConfigurationProvider)
            .ToListAsync(ct);
    }

    /// <summary>
    /// Updates an existing tag in the database using the provided input data.
    /// Retrieves the tag entity by <paramref name="input.Id"/>; if not found, a <see cref="OnlineMarketplace.Helpers.Errors.NotFoundException"/> is thrown.
    /// The input is mapped to <see cref="TagDTO"/> and then to a <see cref="Tag"/> entity, which is updated in the repository.
    /// Handles unique constraint violations and throws a <see cref="OnlineMarketplace.Helpers.Errors.UniqueIndexValidationException"/> if a duplicate is detected.
    /// </summary>
    /// <param name="input">The input model containing the updated information for the tag.</param>
    /// <param name="ct">A cancellation token to cancel the operation if needed.</param>
    /// <returns>
    /// A <see cref="Task{int}"/> representing the asynchronous operation,
    /// containing the identifier of the updated tag.
    /// </returns>
    /// <exception cref="NotFoundException">
    /// Thrown when no tag with the specified <paramref name="input.Id"/> exists in the database.
    /// </exception>
    /// <exception cref="UniqueIndexValidationException">
    /// Thrown when the update would violate a unique constraint in the database.
    /// </exception>
    public async Task<int> UpdateAsync(UpdateTagInput input, CancellationToken ct)
    {
        if (string.IsNullOrEmpty(input.Name))
            throw new InvalidStringTypeException(nameof(input.Name));

        input.Name = input.Name.TrimAll();

        if (!Enum.IsDefined(typeof(ActiveStatus), input.Status))
            throw new InvalidEnumValueException(nameof(ActiveStatus), input.Status.ToString());

        var entity = await _tagRepository.GetAll()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == input.Id, ct);

        if (entity == null)
            throw new NotFoundException(entityName: nameof(Tag), entityId: input.Id);

        var dto = _mapper.Map<TagDTO>(input);
        entity = _mapper.Map<Tag>(dto);

        _tagRepository.Update(entity);

        try
        {
            await _tagRepository.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx &&
                                          (sqlEx.Number == 2601 || sqlEx.Number == 2627))
        {
            var userMessage = SqlExceptionHelper.ParseUniqueIndexError(sqlEx);

            throw new UniqueIndexValidationException(entityName: nameof(TagDTO), propertyName: userMessage);
        }

        return input.Id;
    }

}
