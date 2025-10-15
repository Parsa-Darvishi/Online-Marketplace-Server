using OnlineMarketplace.Application.DTOs;
using OnlineMarketplace.Application.Inputs;

namespace OnlineMarketplace.Application.Interfaces;

public interface ICategoryService
{
    Task AddAsync(CreateNewCategoryInput input, CancellationToken ct);
    IQueryable<CategoryDTO> GetAll();
    IQueryable<CategoryDTO> GetById(int id);
    Task<int> DeleteAsync(int id, CancellationToken ct);
    Task<int> UpdateAsync(UpdateCategoryInput input, CancellationToken ct);
}
