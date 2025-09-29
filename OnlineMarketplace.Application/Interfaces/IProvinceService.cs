using OnlineMarketplace.Application.DTOs;
using OnlineMarketplace.Application.Inputs;

namespace OnlineMarketplace.Application.Interfaces;

public interface IProvinceService
{   
    Task AddAsync(CreateNewProvinceInput input, CancellationToken ct);
    IQueryable<ProvinceDTO> GetAll();
    IQueryable<ProvinceDTO> GetById(int id);
    Task<int> DeleteAsync(int id, CancellationToken ct);
    Task<int> UpdateAsync(UpdateProvinceInput input, CancellationToken ct);
}
