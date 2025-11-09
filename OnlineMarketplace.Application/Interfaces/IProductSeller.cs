using OnlineMarketplace.Application.DTOs;
using OnlineMarketplace.Application.Inputs;

namespace OnlineMarketplace.Application.Interfaces;

public interface IProductSeller
{
    Task AddAsync(CreateNewProductSellerInput input, CancellationToken ct);
    IQueryable<ProductSellerDTO> GetAll();
    IQueryable<ProductSellerDTO> GetById(int id);
    Task<int> DeleteAsync(int id, CancellationToken ct);
    Task<int> UpdateAsync(UpdateProductSellerInput input, CancellationToken ct);
}
