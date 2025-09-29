using AutoMapper;
using Microsoft.EntityFrameworkCore;
using OnlineMarketplace.Application.DTOs;
using OnlineMarketplace.Application.Inputs;
using OnlineMarketplace.Application.Interfaces;
using OnlineMarketplace.DataAccess.Interfaces;
using OnlineMarketplace.Domain.DBModels;
using OnlineMarketplace.Helpers.Errors;

namespace OnlineMarketplace.Application.Services;

public class UnitService(
    IGenericRepository<Unit> unitRepository,
    IMapper mapper
    ) : IUnitService
{
    public async Task AddAsync(CreateNewUnitInput input, CancellationToken ct)
    {
        var dto = mapper.Map<ColorDTO>(input);
        var entity = mapper.Map<Color>(dto);
        // var entity = mapper.Map<Color>(input);
        await unitRepository.AddAsync(entity, ct);
        await unitRepository.SaveChangesAsync(ct);
    }

    public async Task<int> DeleteAsync(int id, CancellationToken ct)
    {
        var entity = await unitRepository.GetAll()
            .FirstOrDefaultAsync(c => c.Id == id, ct);
        if (entity is null)
            throw new NotFoundException(entityName: nameof(Unit), entityId: id);
        unitRepository.Delete(entity);
        await unitRepository.SaveChangesAsync(ct);

        return id;
    }

    public IQueryable<UnitDTO> GetAll()
    {
        throw new NotImplementedException();
    }

    public IQueryable<UnitDTO> GetById(int id)
    {
        throw new NotImplementedException();
    }

    public Task<int> UpdateAsync(UpdateUnitInput input, CancellationToken ct)
    {
        throw new NotImplementedException();
    }
}
