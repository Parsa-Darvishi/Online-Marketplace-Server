using OnlineMarketplace.Application.DTOs;
using OnlineMarketplace.Application.Inputs;

namespace OnlineMarketplace.Application.Interfaces;

public interface IBrand
{
    Task AddAsync(CreateNewBrandInput input, CancellationToken ct);
    IQueryable<BrandDTO> GetAll();
    IQueryable<BrandDTO> GetById(int id);
    Task<int> DeleteAsync(int id, CancellationToken ct);
    Task<int> UpdateAsync(UpdateBrandInput input, CancellationToken ct);
}
