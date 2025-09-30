
using OnlineMarketplace.Application.DTOs;
using OnlineMarketplace.Application.Inputs;

namespace OnlineMarketplace.Application.Interfaces;

public interface ITagService
{
    Task AddAsync(CreateNewTagInput input, CancellationToken ct);
    IQueryable<TagDTO> GetAll();
    IQueryable<TagDTO> GetById(int id);

    Task<IEnumerable<TagDTO>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken ct);

    Task<int> DeleteAsync(int id, CancellationToken ct);
    Task<int> UpdateAsync(UpdateTagInput inpute, CancellationToken ct);
}

