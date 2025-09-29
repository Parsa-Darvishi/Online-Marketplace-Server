using OnlineMarketplace.Application.DTOs;
using OnlineMarketplace.Application.Inputs;

namespace OnlineMarketplace.Application.Interfaces;

public interface IColorService
{
    Task AddAsync(CreateNewColorInput input, CancellationToken ct);
    IQueryable<ColorDTO> GetAll();
    IQueryable<ColorDTO> GetById(int id, CancellationToken ct);
    Task<int> DeleteAsync (int id, CancellationToken ct);
    Task<ColorDTO> UpdateAsync(UpdateColorInput input, CancellationToken ct);
}
