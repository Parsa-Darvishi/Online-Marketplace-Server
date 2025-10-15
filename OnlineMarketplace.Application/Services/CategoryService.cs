using OnlineMarketplace.Application.DTOs;
using OnlineMarketplace.Application.Inputs;
using OnlineMarketplace.Application.Interfaces;

namespace OnlineMarketplace.Application.Services;

public class CategoryService : ICategoryService
{
    public Task AddAsync(CreateNewCategoryInput input, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public Task<int> DeleteAsync(int id, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public IQueryable<CategoryDTO> GetAll()
    {
        throw new NotImplementedException();
    }

    public IQueryable<CategoryDTO> GetById(int id)
    {
        throw new NotImplementedException();
    }

    public Task<int> UpdateAsync(UpdateCategoryInput input, CancellationToken ct)
    {
        throw new NotImplementedException();
    }
}
