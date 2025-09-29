using OnlineMarketplace.Application.DTOs;
using OnlineMarketplace.Application.Inputs;
using OnlineMarketplace.Application.Interfaces;
using OnlineMarketplace.DataAccess.Interfaces;
using OnlineMarketplace.Domain.DBModels;

namespace OnlineMarketplace.Application.Services;

public class TagService(IGenericRepository<Tag> tagRepository) : ITagService
{
    public Task AddAsync(CreateNewTagInput input, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public Task<int> DeleteAsync(int id, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public IQueryable<TagDTO> GetAll()
    {
        throw new NotImplementedException();
    }

    public IQueryable<TagDTO> GetById(int id)
    {
        throw new NotImplementedException();
    }

    public Task<TagDTO> UpdateAsync(UpdateTagInput inpute, CancellationToken ct)
    {
        throw new NotImplementedException();
    }
}
