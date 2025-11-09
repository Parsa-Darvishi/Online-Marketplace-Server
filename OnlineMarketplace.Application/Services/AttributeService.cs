using OnlineMarketplace.Application.DTOs;
using OnlineMarketplace.Application.Inputs;
using OnlineMarketplace.Application.Interfaces;
using OnlineMarketplace.Helpers.Errors;
using Entity = OnlineMarketplace.Domain.DBModels;

namespace OnlineMarketplace.Application.Services;

public class AttributeService : IAttributeService
{
    private readonly List<Entity.Attribute> _attributes = new()
    {
        new Entity.Attribute { Id = 1, CategoryId = 1, Name = "Color", Type = "Text", IsFilterable = true },
        new Entity.Attribute { Id = 2, CategoryId = 1, Name = "Size", Type = "Text", IsFilterable = true },
        new Entity.Attribute { Id = 3, CategoryId = 2, Name = "Material", Type = "Text", IsFilterable = false },
        new Entity.Attribute { Id = 4, CategoryId = 3, Name = "Warranty (Months)", Type = "Number", IsFilterable = true }
    };
    public Task AddAsync(CreateNewAttributeInput input, CancellationToken ct)
    {
        if (input == null)
            throw new ArgumentNullException(nameof(input));

        var newDto = new AttributeDTO
        {
            AttributeId = _attributes.Any() ? _attributes.Max(a => a.Id) + 1 : 1,
            CategoryId = input.CategoryId,
            Name = input.Name,
            Type = input.Type.ToString(),
            IsFilterable = input.IsFilterable
        };

        var entity = new Entity.Attribute
        {
            Id = newDto.AttributeId,
            CategoryId = newDto.CategoryId,
            Name = newDto.Name,
            Type = newDto.Type,
            IsFilterable = newDto.IsFilterable
        };

        _attributes.Add(entity);
        return Task.CompletedTask;
    }

    public Task<int> DeleteAsync(int id, CancellationToken ct)
    {
        var entity = _attributes.FirstOrDefault(a => a.Id == id);
        if (entity == null) throw new DeleteConflictException(nameof(Attribute),id);

        _attributes.Remove(entity);
        return Task.FromResult(1);
    }

    public IQueryable<AttributeDTO> GetAll()
    {
        var dtos = _attributes.Select(e => new AttributeDTO
        {
            AttributeId = e.Id,
            CategoryId = e.CategoryId,
            Name = e.Name,
            Type = e.Type,
            IsFilterable = e.IsFilterable
        });

        return dtos.AsQueryable();
    }

    public IQueryable<AttributeDTO> GetById(int id)
    {
        var dtos = _attributes
            .Where(a => a.Id == id)
            .Select(a => new AttributeDTO 
            {
            AttributeId = a.Id,
            CategoryId = a.CategoryId,
            Name = a.Name,
            Type = a.Type,
            IsFilterable = a.IsFilterable
            });

        return dtos.AsQueryable();
    }

    public Task<int> UpdateAsync(UpdateAttributeInput input, CancellationToken ct)
    {
        if (input == null)
            throw new ArgumentNullException(nameof(input));

        var entity = _attributes.FirstOrDefault(a => a.Id == input.AttributeId);
        if (entity == null) throw new NotFoundException(nameof(input), input.AttributeId);

        var dto = new AttributeDTO
        {
            AttributeId = entity.Id,
            CategoryId = input.CategoryId,
            Name = input.Name,
            Type = input.Type.ToString(),
            IsFilterable = input.IsFilterable
        };

        entity.CategoryId = dto.CategoryId;
        entity.Name = dto.Name;
        entity.Type = dto.Type;
        entity.IsFilterable = dto.IsFilterable;

        return Task.FromResult(1);
    }
}
