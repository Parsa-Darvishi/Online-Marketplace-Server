using OnlineMarketplace.Application.DTOs;
using OnlineMarketplace.Application.Inputs;

namespace OnlineMarketplace.Application.Interfaces;

public interface IProductDetailsService
{
    Task AddAsync(CreateNewProductDetailsInput input, CancellationToken ct);
    IQueryable<ProductDetailDTO> GetAll();
    IQueryable<ProductDetailDTO> GetById(int id);
    Task<int> DeleteAsync(int id, CancellationToken ct);
    Task<int> UpdateAsync(UpdateProductDetailsInput input, CancellationToken ct);
}
