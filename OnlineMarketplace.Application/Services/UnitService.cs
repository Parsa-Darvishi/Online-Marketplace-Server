using OnlineMarketplace.Application.DTOs;
using OnlineMarketplace.Application.Inputs;
using OnlineMarketplace.Application.Interfaces;
using OnlineMarketplace.DataAccess.Interfaces;
using OnlineMarketplace.Domain.DBModels;

namespace OnlineMarketplace.Application.Services;

public class UnitService(IGenericRepository<Unit> unitRepository) : IUnitService
{
    public Task AddAsync(CreateNewUnitInput inpute, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public Task<int> DeleteAsync(int id, CancellationToken ct)
    {
        throw new NotImplementedException();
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
