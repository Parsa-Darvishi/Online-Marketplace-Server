using OnlineMarketplace.Application.DTOs;
using OnlineMarketplace.Application.Inputs;

namespace OnlineMarketplace.Application.Interfaces;

public interface IProductFeatureService
{
    Task AddAsync(CreateNewProductFeatureInput input, CancellationToken ct);
    IQueryable<ProductFeatureDTO> GetAll();
    IQueryable<ProductFeatureDTO> GetById(int id);
    Task<int> UpdateAsync(UpdateProductFeatureInput input, CancellationToken ct);
    Task<int> DeleteAsync(int id, CancellationToken ct);
}
