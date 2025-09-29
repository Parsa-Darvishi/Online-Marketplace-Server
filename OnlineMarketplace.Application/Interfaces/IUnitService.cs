using OnlineMarketplace.Application.DTOs;
using OnlineMarketplace.Application.Inputs;

namespace OnlineMarketplace.Application.Interfaces;

public interface IUnitService
{
    Task AddAsync(CreateNewUnitInput inpute,CancellationToken ct);
    IQueryable<UnitDTO> GetAll();
    IQueryable<UnitDTO> GetById(int id);
    Task<int> DeleteAsync(int id, CancellationToken ct);
    Task<int> UpdateAsync (UpdateUnitInput input, CancellationToken ct);
}
