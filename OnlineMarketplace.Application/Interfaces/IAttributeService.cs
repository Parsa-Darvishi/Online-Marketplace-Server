using OnlineMarketplace.Application.DTOs;
using OnlineMarketplace.Application.Inputs;

namespace OnlineMarketplace.Application.Interfaces;

public interface IAttributeService
{
    Task AddAsync(CreateNewAttributeInput input, CancellationToken ct);
    IQueryable<AttributeDTO> GetAll();
    IQueryable<AttributeDTO> GetById(int id);
    Task<int> DeleteAsync(int id, CancellationToken ct);
    Task<int> UpdateAsync(UpdateAttributeInput input, CancellationToken ct);
}
