using OnlineMarketplace.Application.DTOs;
using OnlineMarketplace.Application.Inputs;
using OnlineMarketplace.Application.Interfaces;
using OnlineMarketplace.DataAccess.Interfaces;
using OnlineMarketplace.Domain.DBModels;

namespace OnlineMarketplace.Application.Services;

public class ColorService(IGenericRepository<Color> colorRepository) : IColorService
{
    public Task AddAsync(CreateNewColorInput input, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public Task<int> DeleteAsync(int id, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public IQueryable<ColorDTO> GetAll()
    {
        throw new NotImplementedException();
    }

    public IQueryable<ColorDTO> GetById(int id, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public Task<ColorDTO> UpdateAsync(UpdateColorInput input, CancellationToken ct)
    {
        throw new NotImplementedException();
    }
}
