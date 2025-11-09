using OnlineMarketplace.Application.DTOs;
using OnlineMarketplace.Application.Inputs;

namespace OnlineMarketplace.Application.Interfaces;

public interface IProductImageService
{
    Task AddAsync(CreateNewProductImageInput input, CancellationToken ct);
    IQueryable<ProductImageDTO> GetAll();
    IQueryable<ProductImageDTO> GetById(int id);
    Task<int> DeleteAsync(int id, CancellationToken ct);
    Task<int> UpdateAsync(UpdateProductImageInput input, CancellationToken ct);
}
