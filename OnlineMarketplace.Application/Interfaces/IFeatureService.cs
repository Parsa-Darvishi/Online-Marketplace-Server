using OnlineMarketplace.Application.DTOs;
using OnlineMarketplace.Application.Inputs;

namespace OnlineMarketplace.Application.Interfaces;

public interface IFeatureService
{
    Task AddAsync(CreateNewFeatureInput input, CancellationToken ct);
    IQueryable<FeatureDTO> GetAll();
    IQueryable<FeatureDTO> GetById(int id);
    Task<int> DeleteAsync(int id, CancellationToken ct);
    Task<int> UpdateAsync(UpdateFeatureInput input, CancellationToken ct);
}
