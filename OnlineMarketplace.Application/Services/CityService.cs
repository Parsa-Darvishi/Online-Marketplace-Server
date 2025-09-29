using OnlineMarketplace.Application.DTOs;
using OnlineMarketplace.Application.Inputs;
using OnlineMarketplace.Application.Interfaces;
using OnlineMarketplace.DataAccess.Interfaces;
using OnlineMarketplace.Domain.DBModels;

namespace OnlineMarketplace.Application.Services;


public class CityService(IGenericRepository<City> cityRepository) : ICityService
{
    public Task AddAsync(CreateNewCityInput input, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public Task<int> DeleteAsync(int id, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public IQueryable<CityDTO> GetAll()
    {
        throw new NotImplementedException();
    }

    public IQueryable<CityDTO> GetById(int id)
    {
        throw new NotImplementedException();
    }

    public Task<int> UpdateAsync(UpdateCityInput input, CancellationToken ct)
    {
        throw new NotImplementedException();
    }
}
