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
using OnlineMarketplace.Helpers.Errors;

namespace OnlineMarketplace.Application.Services;

public class ColorService(
    IGenericRepository<Color> colorRepository,
    IMapper mapper
    ) : IColorService
{
    public async Task AddAsync(CreateNewColorInput input, CancellationToken ct)
    {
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

    public IQueryable<ColorDTO> GetAll()
    {
        return colorRepository.GetAll()
             .ProjectTo<ColorDTO>(mapper.ConfigurationProvider);
    }

    public IQueryable<ColorDTO> GetById(int id)
    {
        return colorRepository.GetAll()
            .Where(c => c.Id == id)
            .ProjectTo<ColorDTO>(mapper.ConfigurationProvider); 
    }

    public async Task<int> UpdateAsync(UpdateColorInput input, CancellationToken ct)
    {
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
