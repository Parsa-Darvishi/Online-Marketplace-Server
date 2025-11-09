using OnlineMarketplace.Application.DTOs;
using OnlineMarketplace.Application.Inputs;

namespace OnlineMarketplace.Application.Interfaces;

public interface IProductAttributeService
{
    Task AddAsync(CreateNewProductAttributeInput input, CancellationToken ct);
    IQueryable<ProductAttributeDTO> GetAll();
    IQueryable<ProductAttributeDTO> GetById(int id);
    Task<int> DeleteAsync(int id, CancellationToken ct);
    Task<int> UpdateAsync(UpdateProductAttributeInput input, CancellationToken ct);
}
