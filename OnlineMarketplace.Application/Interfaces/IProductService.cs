using OnlineMarketplace.Application.DTOs;
using OnlineMarketplace.Application.Inputs;
using OnlineMarketplace.Domain.DBModels;

namespace OnlineMarketplace.Application.Interfaces;

public interface IProductService
{
    Task AddAsync(CreateNewProductInput input, CancellationToken ct);
    IQueryable<ProductDTO> GetAll();
    IQueryable<ProductDTO> GetById(int id);
    Task<int> UpdateAsync(UpdateProductInput input, CancellationToken ct);
    Task<int> AddImageAsync(string ImageAdress, int id, CancellationToken ct);
    Task<int> DeleteAsync(int id, CancellationToken ct);
}
