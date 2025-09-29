using OnlineMarketplace.Application.DTOs;
using OnlineMarketplace.Application.Inputs;
using OnlineMarketplace.Application.Interfaces;
using OnlineMarketplace.DataAccess.Interfaces;
using OnlineMarketplace.Domain.DBModels;

namespace OnlineMarketplace.Application.Services;

public class ProvinceService(IGenericRepository<Province> provinceRepository) : IProvinceService
{
    public Task AddAsync(CreateNewProvinceInput input, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public Task<int> DeleteAsync(int id, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public IQueryable<ProvinceDTO> GetAll()
    {
        throw new NotImplementedException();
    }

    public IQueryable<ProvinceDTO> GetById(int id)
    {
        throw new NotImplementedException();
    }

    public Task<int> UpdateAsync(UpdateProvinceInput input, CancellationToken ct)
    {
        throw new NotImplementedException();
    }
}
