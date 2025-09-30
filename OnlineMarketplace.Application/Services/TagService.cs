using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using OnlineMarketplace.Application.DTOs;
using OnlineMarketplace.Application.Inputs;
using OnlineMarketplace.Application.Interfaces;
using OnlineMarketplace.DataAccess.Interfaces;
using OnlineMarketplace.Domain.DBModels;
using OnlineMarketplace.Helpers.Errors;

namespace OnlineMarketplace.Application.Services;

public class TagService(
    IGenericRepository<Tag> tagRepository,
    IMapper mapper
    ) : ITagService
{
    public async Task AddAsync(CreateNewTagInput input, CancellationToken ct)
    {
        var dto = mapper.Map<TagDTO>(input);
        var tag = mapper.Map<Tag>(dto);
        await tagRepository.AddAsync(tag);
        await tagRepository.SaveChangesAsync(ct);
    }

    public async Task<int> DeleteAsync(int id, CancellationToken ct)
    {
        var tag = await tagRepository.GetAll()
            .FirstOrDefaultAsync(t => t.Id == id, ct);
        if (tag is null)
            throw new NotFoundException(entityName: nameof(Tag), entityId: id);
        tagRepository.Delete(tag);
        await tagRepository.SaveChangesAsync(ct);
        return id;
    }

    public IQueryable<TagDTO> GetAll()
    {
        return tagRepository.GetAll()
            .ProjectTo<TagDTO>(mapper.ConfigurationProvider);
    }

    public IQueryable<TagDTO> GetById(int id)
    {
        return tagRepository.GetAll()
            .Where(c => c.Id == id)
            .ProjectTo<TagDTO>(mapper.ConfigurationProvider);
    }

    public async Task<IEnumerable<TagDTO>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken ct)
    {
        var idList = ids.Distinct().ToList();

        return await tagRepository.GetAll()
            .Where(t => idList.Contains(t.Id))
            .ProjectTo<TagDTO>(mapper.ConfigurationProvider)
            .ToListAsync(ct);
    }

    public async Task<int> UpdateAsync(UpdateTagInput input, CancellationToken ct)
    {
        var entity = await tagRepository.GetAll()
            .FirstOrDefaultAsync(x => x.Id == input.Id, ct);

        if (entity is null)
            throw new NotFoundException(nameof(Tag), input.Id);

        var dto = mapper.Map<TagDTO>(input);
        entity = mapper.Map<Tag>(dto);
        tagRepository.Update(entity);
        await tagRepository.SaveChangesAsync(ct);

        return input.Id;
    }
}
