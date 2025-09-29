using OnlineMarketplace.Application.DTOs;
using OnlineMarketplace.Application.Inputs;
using OnlineMarketplace.DataAccess.Interfaces;
using OnlineMarketplace.Domain.DBModels;

namespace OnlineMarketplace.Application.Interfaces;

public interface ICityService
{
    Task AddAsync(CreateNewCityInput input, CancellationToken ct);
    IQueryable<CityDTO> GetAll();
    IQueryable<CityDTO> GetById(int id);
    Task<int> UpdateAsync(UpdateCityInput input, CancellationToken ct);
    Task<int> DeleteAsync(int id, CancellationToken ct);
}
